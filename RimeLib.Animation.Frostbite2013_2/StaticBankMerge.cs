using RimeLib.Animation.EA;
using RimeLib.Animation.EA.GenericData;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RimeLib.Animation.Frostbite2013_2
{
    /// <summary>
    /// Merges what a set of root assets reaches in one static (level) ANT bank into another: e.g. an SP level's AI
    /// soldier actors and controllers into an MP level's bank, which holds none of them.
    /// </summary>
    /// <remarks>
    /// A static bank (packaging 3) is [u32 3][meta][GD stream]. The meta (big-endian words) holds at +0 its size,
    /// +8 the static asset count, +0xC the pending static imports, +0x10 the linear allocator size, +0x24 the import
    /// bucket size, +0x28 the entries a bucket holds, +0x2C the flat import count, +0x30 the import slots, +0x34 the
    /// GUID map's size; from +0x38 the GUID map (20 bytes: the guid's bytes, a little-endian key; sorted by the bytes;
    /// only GUIDs looked up from outside the bank), then the import slots (12 bytes: bundle key, pointer, type; FF
    /// empty). Inside the bank an asset is referenced by an int key in a Guid field's first dword: static assets are
    /// 0x80000 | index, bundle assets (clips) a key below the bank's non-static count, resolved through the slots.
    /// The merge:
    /// <list type="bullet">
    /// <item>walks the roots' closure in the source bank, stopping at assets the target has under the same GUID;</item>
    /// <item>pairs the scene-op matrix's animatables and scene ops by slot, then walks each pair's trees side by side
    /// and pairs every same-type asset (rig, skeleton, DOF layouts, signals): the source's controllers then bind to
    /// what the target's actors and scene ops use, not copies nothing poses or writes;</item>
    /// <item>copies the rest raw after the target's data blobs, its keys patched (each copy is read back and
    /// checked), and unions the reflection;</item>
    /// <item>rebuilds the GUID map and import slots and updates the meta counts.</item>
    /// </list>
    /// </remarks>
    public static class StaticBankMerge
    {
        const uint StaticBit = 0x80000;
        const int MetaHeader = 56;

        public class Result
        {
            public byte[] Bank { get; set; } = Array.Empty<byte>();
            public int Closure { get; set; }
            public int Shared { get; set; }
            public int Copied { get; set; }
            public int Paired { get; set; }
            public int DroppedImports { get; set; }
            public int RootsResolved { get; set; }
            public int Roots { get; set; }
        }

        class Bank
        {
            public byte[] Bytes = Array.Empty<byte>();
            public byte[] Meta = Array.Empty<byte>();
            public Archive Archive = new Archive();
            public Dictionary<Guid, uint> GuidMap = new Dictionary<Guid, uint>();
            public Dictionary<uint, Instance> ByKey = new Dictionary<uint, Instance>();
        }

        static Bank Load(byte[] bytes)
        {
            var r = new RimeReader(new MemoryStream(bytes), Endianness.BigEndian, false);
            r.ReadUInt32();
            var metaBytes = r.ReadUInt32();
            var b = new Bank { Bytes = bytes, Meta = bytes.AsSpan(4, (int)metaBytes).ToArray() };
            r.Seek(4 + metaBytes, SeekOrigin.Begin);
            b.Archive.Deserialize(r);
            var sz = (int)BE(b.Meta, 0x34);
            for (int o = MetaHeader; o < MetaHeader + sz; o += 20)
                b.GuidMap[new Guid(b.Meta.AsSpan(o, 16))] = BitConverter.ToUInt32(b.Meta, o + 16);
            foreach (var o in b.Archive.Objects)
                b.ByKey[OwnKey(o)] = o;
            return b;
        }

        /// <summary>The GD stream's root blob, the reflection blob in it and where the reflection ends in it.</summary>
        static Blob Root(byte[] bytes, out RelocatableBlob reflection, out int reflectionEnd, List<RelocatableBlob>? data)
        {
            var r = new RimeReader(new MemoryStream(bytes), Endianness.BigEndian, false);
            r.ReadUInt32();
            var mb = r.ReadUInt32();
            r.Seek(4 + mb, SeekOrigin.Begin);
            var root = new Blob(r);
            using var rs = root.GetReader();
            rs.ReadUInt32();
            reflection = new RelocatableBlob(rs);
            reflectionEnd = (int)rs.Position;
            if (data != null)
                while (rs.Position < rs.Length)
                    data.Add(new RelocatableBlob(rs));
            return root;
        }

        static IEnumerable<Guid> Guids(object? v)
        {
            switch (v)
            {
                case Guid g:
                    yield return g;
                    break;
                case Instance i:
                    foreach (var x in i.Values)
                        foreach (var y in Guids(x))
                            yield return y;
                    break;
                case System.Collections.IEnumerable e when v is not string && v is not byte[]:
                    foreach (var x in e)
                        foreach (var y in Guids(x))
                            yield return y;
                    break;
            }
        }

        static uint Key(Guid g) => BitConverter.ToUInt32(g.ToByteArray(), 0);
        static uint OwnKey(Instance o) => Key((Guid)o.Values[0]!);
        static bool IsStatic(uint k) => (k & StaticBit) != 0;
        static uint BE(byte[] b, int o) => (uint)(b[o] << 24 | b[o + 1] << 16 | b[o + 2] << 8 | b[o + 3]);
        static void PutBE(byte[] b, int o, uint v)
        {
            b[o] = (byte)(v >> 24);
            b[o + 1] = (byte)(v >> 16);
            b[o + 2] = (byte)(v >> 8);
            b[o + 3] = (byte)v;
        }
        static int CompareGuidBytes(byte[] x, byte[] y)
        {
            for (int i = 0; i < 16; i++)
                if (x[i] != y[i])
                    return x[i].CompareTo(y[i]);
            return 0;
        }

        /// <summary>The scene-op matrix's entries in one of its slot arrays (the same slots in every bank of a game).</summary>
        static List<uint> MatrixSlots(Archive a, string field) =>
            a.Objects.Where(o => o.Layout.Name == "SceneOpMatrixAsset").SelectMany(o => Guids(o[field])).Select(Key).ToList();

        /// <summary>
        /// Source asset key -> the target asset that stands for it: the matrix's animatables and scene ops by slot, then
        /// whatever their trees reach, same field and index, same type.
        /// </summary>
        static Dictionary<uint, uint> Pair(Bank src, Bank dst, Action<string> log)
        {
            var paired = new Dictionary<uint, uint>();
            foreach (var field in new[] { "AnimatableAssets", "SceneOpAssets" })
            {
                var s = MatrixSlots(src.Archive, field);
                var d = MatrixSlots(dst.Archive, field);
                if (s.Count != d.Count)
                    throw new InvalidDataException($"scene-op matrices differ: {field} {s.Count} in the source, {d.Count} in the target");
                int n = 0;
                for (int i = 0; i < s.Count; i++)
                    if (s[i] != 0 && d[i] != 0)
                    {
                        paired[s[i]] = d[i];
                        n++;
                    }
                log($"scene-op matrix {field}: {n} of {s.Count} slots paired");
            }
            var work = new Queue<(uint, uint)>(paired.Select(kv => (kv.Key, kv.Value)));
            int before = paired.Count;
            while (work.Count > 0)
            {
                var (sk, dk) = work.Dequeue();
                if (!src.ByKey.TryGetValue(sk, out var so) || !dst.ByKey.TryGetValue(dk, out var dob) || so.Layout.Name != dob.Layout.Name)
                    continue;
                for (int f = 1; f < so.Layout.Fields.Length && f < dob.Layout.Fields.Length; f++)
                {
                    var sg = Guids(so.Values[f]).Select(Key).ToList();
                    var dg = Guids(dob.Values[f]).Select(Key).ToList();
                    if (sg.Count != dg.Count)
                        continue;
                    for (int n = 0; n < sg.Count; n++)
                    {
                        uint a = sg[n], b = dg[n];
                        if (!IsStatic(a) || !IsStatic(b) || paired.ContainsKey(a))
                            continue;
                        if (!src.ByKey.TryGetValue(a, out var ao) || !dst.ByKey.TryGetValue(b, out var bo) || ao.Layout.Name != bo.Layout.Name)
                            continue;
                        paired[a] = b;
                        work.Enqueue((a, b));
                    }
                }
            }
            log($"paired through their trees: {paired.Count - before} more assets");
            return paired;
        }

        public static Result Merge(byte[] sourceBank, byte[] targetBank, IEnumerable<Guid> roots, Action<string>? log = null)
        {
            log ??= _ => { };
            var src = Load(sourceBank);
            var dst = Load(targetBank);
            var srcRaw = new List<RelocatableBlob>();
            Root(sourceBank, out _, out _, srcRaw);
            var srcRev = src.GuidMap.GroupBy(kv => kv.Value).ToDictionary(x => x.Key, x => x.First().Key);
            var srcIndex = new Dictionary<uint, int>();
            for (int i = 0; i < src.Archive.Objects.Count; i++)
                srcIndex[OwnKey(src.Archive.Objects[i])] = i;

            var paired = Pair(src, dst, log);
            bool SameGuidInTarget(uint k, out uint dk)
            {
                dk = 0;
                return srcRev.TryGetValue(k, out var g) && dst.GuidMap.TryGetValue(g, out dk) && IsStatic(dk);
            }
            bool InTarget(uint k) => paired.ContainsKey(k) || SameGuidInTarget(k, out _);

            // the closure: every static asset the roots reach, up to the ones the target has
            var rootList = roots.Distinct().ToList();
            var seen = new HashSet<uint>();
            var queue = new Queue<uint>();
            foreach (var g in rootList)
                if (src.GuidMap.TryGetValue(g, out var k) && !dst.GuidMap.ContainsKey(g) && seen.Add(k))
                    queue.Enqueue(k);
            var nonStatic = new HashSet<uint>();
            while (queue.Count > 0)
            {
                var k = queue.Dequeue();
                if (InTarget(k))
                    continue;
                foreach (var r in src.Archive.Objects[srcIndex[k]].Values.Skip(1).SelectMany(Guids).Select(Key))
                {
                    if (r == 0)
                        continue;
                    if (!IsStatic(r))
                        nonStatic.Add(r);
                    else if (seen.Add(r))
                        queue.Enqueue(r);
                }
            }
            // a bundle asset (clip) a copy imports: the target's key for its guid; one the source's map has no guid for
            // can't be found in the target either - the reference is dropped (null)
            var bundleMap = new Dictionary<uint, uint>();
            foreach (var k in nonStatic)
                bundleMap[k] = srcRev.TryGetValue(k, out var g) && dst.GuidMap.TryGetValue(g, out var dk) ? dk : 0;
            int dropped = bundleMap.Values.Count(v => v == 0);
            log($"bundle references {nonStatic.Count}: {nonStatic.Count - dropped} found in the target, {dropped} dropped");

            // keys: an asset the target has (paired, or the same guid) is the target's; every other a new static index
            uint assetCount = BE(dst.Meta, 8);
            var map = new Dictionary<uint, uint>();
            var copy = new List<int>();
            int shared = 0;
            for (int i = 0; i < src.Archive.Objects.Count; i++)
            {
                var k = OwnKey(src.Archive.Objects[i]);
                if (!seen.Contains(k))
                    continue;
                if (paired.TryGetValue(k, out var pk) || SameGuidInTarget(k, out pk))
                {
                    map[k] = pk;
                    shared++;
                    continue;
                }
                map[k] = StaticBit | (assetCount + (uint)copy.Count);
                copy.Add(i);
            }
            uint MapKey(uint k) => IsStatic(k) ? map[k] : bundleMap[k];

            // the copies, their keys patched where the deserialized object has them (same keys, same order)
            var blobs = new List<RelocatableBlob>();
            long payload = 0;
            int imports = 0;
            var newSlots = new List<uint>();
            foreach (var i in copy)
            {
                var obj = src.Archive.Objects[i];
                var rb = srcRaw[i];
                var d = (byte[])rb.Data.Clone();
                int end = (int)rb.RelocationTableOffset - 16;
                var want = obj.Values.SelectMany(Guids).Select(Key).Where(k => k != 0).ToList();
                var left = want.GroupBy(k => k).ToDictionary(x => x.Key, x => x.Count());
                int at = 0;
                for (int o = 0; o + 16 <= end && at < want.Count; o += 4)
                {
                    var k = BE(d, o);
                    if (!left.TryGetValue(k, out var c) || c == 0)
                        continue;
                    bool zeros = true;
                    for (int z = 4; z < 16; z++)
                        if (d[o + z] != 0)
                        {
                            zeros = false;
                            break;
                        }
                    if (!zeros)
                        continue;
                    var nk = MapKey(k);
                    PutBE(d, o, nk);
                    if (nk != 0 && !IsStatic(nk))
                        newSlots.Add(nk);
                    left[k] = c - 1;
                    at++;
                    o += 12;
                }
                if (at != want.Count)
                    throw new InvalidDataException($"{obj.Layout.Name}: patched {at} keys of {want.Count}");
                var nb = new RelocatableBlob { Type = rb.Type, BigEndian = rb.BigEndian, Data = d, RelocationTableOffset = rb.RelocationTableOffset };
                using (var vr = nb.GetReader())
                {
                    var db = new DataBlob(src.Archive.Reflection!);
                    db.Deserialize(vr);
                    var back = db.Root!.Values.SelectMany(Guids).Select(Key).ToList();
                    var exp = obj.Values.SelectMany(Guids).Select(Key).Select(k => k == 0 ? 0 : MapKey(k)).ToList();
                    if (!back.SequenceEqual(exp))
                        throw new InvalidDataException($"{obj.Layout.Name}: patched keys read back wrong");
                }
                imports += want.Count - 1;
                payload += end;
                blobs.Add(nb);
            }

            // the GD stream: the reflection (the target's layouts and the source's it lacks), the target's data, the copies
            var root = Root(targetBank, out _, out var reflEnd, null);
            var byHash = dst.Archive.Reflection!.Layouts.ToDictionary(l => l.Hash);
            var srcOnly = src.Archive.Reflection!.Layouts.Where(l => !byHash.ContainsKey(l.Hash)).ToList();
            foreach (var l in srcOnly)
                byHash[l.Hash] = l;
            foreach (var l in srcOnly)
                foreach (var f in l.Fields)
                    if (f.Layout != null)
                        f.Layout = byHash[f.Layout.Hash];
            var union = new Reflection { Layouts = byHash.Values.ToArray() };
            var reflBlob = new RelocatableBlob(GenericDataBlobType.Reflection, true, union.Payload(Endianness.BigEndian, out var up), up);
            var ms = new MemoryStream();
            using (var w = new RimeWriter(ms, Endianness.BigEndian, true))
            {
                w.Write(BE(root.Data, 0));
                reflBlob.Serialize(w);
                w.Write(root.Data.AsSpan(reflEnd).ToArray());
                foreach (var b in blobs)
                    b.Serialize(w);
                w.Flush();
            }
            var stream = ms.ToArray();
            if (blobs.Count > 0)
                PutBE(stream, 0, System.Math.Max(BE(stream, 0), (uint)blobs.Max(b => b.Data.Length)));
            root.Data = stream;

            // the GUID map: the target's, the copies' guids and the paired source guids the closure reached (looked up
            // from outside, they resolve to the target's assets)
            var dm = dst.Meta;
            var entries = new List<(byte[] G, byte[] V)>();
            int gsz = (int)BE(dm, 0x34);
            for (int o = MetaHeader; o < MetaHeader + gsz; o += 20)
                entries.Add((dm.AsSpan(o, 16).ToArray(), dm.AsSpan(o + 16, 4).ToArray()));
            foreach (var i in copy)
            {
                var k = OwnKey(src.Archive.Objects[i]);
                if (srcRev.TryGetValue(k, out var g) && !dst.GuidMap.ContainsKey(g))
                    entries.Add((g.ToByteArray(), BitConverter.GetBytes(map[k])));
            }
            foreach (var (sk, dk) in paired)
                if (seen.Contains(sk) && srcRev.TryGetValue(sk, out var g) && !dst.GuidMap.ContainsKey(g))
                    entries.Add((g.ToByteArray(), BitConverter.GetBytes(dk)));
            entries.Sort((x, y) => CompareGuidBytes(x.G, y.G));

            // the import slots: one per static import of a bundle asset, bucket key / BucketSize holding BucketEntries
            // slots in key order - the target's plus the copies', the buckets widened to fit
            uint bucketSize = BE(dm, 0x24), oldEntries = BE(dm, 0x28), oldSlots = BE(dm, 0x30);
            int slotsAt = MetaHeader + gsz;
            var slots = new List<(uint K, byte[] E)>();
            for (int e = 0; e < oldSlots; e++)
            {
                var sk = BE(dm, slotsAt + e * 12);
                if (sk != 0xFFFFFFFF)
                    slots.Add((sk, dm.AsSpan(slotsAt + e * 12, 12).ToArray()));
            }
            foreach (var k in newSlots)
            {
                var e = new byte[12];
                PutBE(e, 0, k);
                slots.Add((k, e));
            }
            int buckets = (int)(oldSlots / oldEntries);
            var byBucket = slots.GroupBy(x => (int)(x.K / bucketSize)).ToDictionary(x => x.Key, x => x.OrderBy(y => y.K).ToList());
            if (byBucket.Count > 0 && byBucket.Keys.Max() >= buckets)
                throw new InvalidDataException("an import key past the buckets");
            uint perBucket = byBucket.Count == 0 ? oldEntries : (uint)System.Math.Max(oldEntries, byBucket.Values.Max(x => x.Count));
            var tail = new byte[buckets * perBucket * 12];
            Array.Fill(tail, (byte)0xFF);
            foreach (var (b, l) in byBucket)
                for (int e = 0; e < l.Count; e++)
                    Array.Copy(l[e].E, 0, tail, (b * perBucket + e) * 12, 12);

            var meta = new byte[MetaHeader + entries.Count * 20 + tail.Length];
            Array.Copy(dm, meta, MetaHeader);
            for (int e = 0; e < entries.Count; e++)
            {
                Array.Copy(entries[e].G, 0, meta, MetaHeader + e * 20, 16);
                Array.Copy(entries[e].V, 0, meta, MetaHeader + e * 20 + 16, 4);
            }
            Array.Copy(tail, 0, meta, MetaHeader + entries.Count * 20, tail.Length);
            PutBE(meta, 0, (uint)meta.Length);
            PutBE(meta, 8, assetCount + (uint)copy.Count);
            PutBE(meta, 0xC, BE(dm, 0xC) + (uint)imports);
            // the linear allocator: an overestimate is fine, short is not
            PutBE(meta, 0x10, BE(dm, 0x10) + (uint)(payload + 0x100000));
            PutBE(meta, 0x28, perBucket);
            PutBE(meta, 0x2C, BE(dm, 0x2C) + (uint)newSlots.Count);
            PutBE(meta, 0x30, (uint)(buckets * perBucket));
            PutBE(meta, 0x34, (uint)(entries.Count * 20));

            var outStream = new MemoryStream();
            using (var w = new RimeWriter(outStream, Endianness.BigEndian, true))
            {
                w.Write(3u);
                w.Write(meta);
                root.Serialize(w);
                w.Flush();
            }
            var result = new Result
            {
                Bank = outStream.ToArray(),
                Closure = seen.Count,
                Shared = shared,
                Copied = copy.Count,
                Paired = paired.Count,
                DroppedImports = dropped,
                Roots = rootList.Count,
            };
            var check = Load(result.Bank);
            if (check.Archive.Objects.Count != dst.Archive.Objects.Count + copy.Count)
                throw new InvalidDataException($"the merged bank reads back {check.Archive.Objects.Count} assets, not {dst.Archive.Objects.Count + copy.Count}");
            result.RootsResolved = rootList.Count(r => check.GuidMap.ContainsKey(r));
            log($"closure {seen.Count}: {shared} the target's, {copy.Count} copied; roots resolved {result.RootsResolved}/{rootList.Count}");
            return result;
        }
    }
}
