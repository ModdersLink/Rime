using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Texture.Images;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Mounts a built superbundle next to the game and checks every texture it carries the way the renderer will create it: a header the codec reads, dimensions and a mip count that fit each other, a chunk that is mounted and the size the header gives, and a chunkMeta firstMip equal to the header's mip base. A texture that fails here is one CreateTexture2D refuses in game (E_INVALIDARG), which kills the client.")]
    public class CheckBuiltTexturesCommand : Command
    {
        [CommandArgument(Description = "The built superbundle's .sb file.")]
        public FileInfo? Path { get; set; }

        [CommandArgument(Description = "How many failing textures to list.", Optional = true)]
        public int List { get; set; } = 50;

        [CommandArgument(Description = "Comma-separated bundles of the game that always load with the superbundle (the level it is built for): a texture one of them carries counts as carried.", Optional = true)]
        public string? With { get; set; }

        [CommandArgument(Description = "Comma-separated bundles of the level the superbundle is built for (its main bundle and every gamemode bundle; one ending in '/' names every bundle under it, win32/levels/xp5_002/): each partition a built bundle carries that one of them also carries is listed, since the same partition loaded twice (a breakable above all) can kill the server.", Optional = true)]
        public string? Level { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Path is not { Exists: true })
            {
                p_Writer.WriteLine("usage: check_built_textures <built.sb> [list] [with] [level]");
                return false;
            }

            var s_Context = (GameContext)p_Context;
            var s_Mounter = s_Context.GetMounter();
            var s_Codec = EngineInterfaceRegistry.Create<ITextureCodec>(s_Mounter.GetEngineType());
            var s_Name = "check/" + System.IO.Path.GetFileNameWithoutExtension(Path.Name) + "_" + DateTime.Now.Ticks;
            s_Context.MountStandaloneSuperbundle(s_Name, Path.FullName, true);

            bool Ours(IObjectVariant p_V) => p_V.GetContainedSuperbundle().Equals(s_Name, StringComparison.OrdinalIgnoreCase);
            var s_With = (With ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            bool Loaded(IObjectVariant p_V) => p_V.GetContainedBundle() is { } s_B && s_With.Contains(s_B);

            var s_Problems = new List<string>();
            int s_Checked = 0;
            foreach (var (s_Key, s_Resource) in s_Mounter.GetResources())
            {
                foreach (var s_Variant in s_Resource.Variants.Where(p_V => Ours(p_V) && p_V.GetResourceType() == ResourceType.DxTexture))
                {
                    ++s_Checked;
                    var s_Problem = Check(s_Mounter, s_Codec, s_Key, s_Variant, Ours);
                    if (s_Problem != null)
                        s_Problems.Add($"{s_Key} in {s_Variant.GetContainedBundle()}: {s_Problem}");
                }
            }

            p_Writer.WriteLine($"{s_Checked} texture(s) in {Path.Name}: {s_Checked - s_Problems.Count} fine, {s_Problems.Count} the renderer would refuse.");

            // A texture the level also ships: the client ends up with one header and one chunk per name and id, and
            // ours must agree with the game's or the pair it creates from is mismatched (CreateTexture2D E_INVALIDARG at
            // the GAZ-3937 Vodnik on MP_007, which ships the Vodnik itself).
            var s_Clashes = new List<string>();
            foreach (var (s_Key, s_Resource) in s_Mounter.GetResources())
            {
                var s_OursTex = s_Resource.Variants.FirstOrDefault(p_V => Ours(p_V) && p_V.GetResourceType() == ResourceType.DxTexture);
                if (s_OursTex == null)
                    continue;
                var s_Header = MountedTextures.Read(s_OursTex);
                foreach (var s_Game in s_Resource.Variants.Where(p_V => !Ours(p_V)))
                {
                    var s_GameHeader = MountedTextures.Read(s_Game);
                    if (!s_GameHeader.AsSpan().SequenceEqual(s_Header))
                    {
                        string s_Why;
                        try
                        {
                            var s_A = s_Codec.Decode(s_Key, s_Header, Array.Empty<byte>());
                            var s_B = s_Codec.Decode(s_Key, s_GameHeader, Array.Empty<byte>());
                            s_Why = $"ours {s_A.Format} {s_A.Width}x{s_A.Height} mips {s_A.MipCount} from {s_A.MipBaseIndex} chunk {s_A.ChunkId}, "
                                + $"{s_Game.GetContainedBundle()}'s {s_B.Format} {s_B.Width}x{s_B.Height} mips {s_B.MipCount} from {s_B.MipBaseIndex} chunk {s_B.ChunkId}";
                        }
                        catch (Exception s_Ex)
                        {
                            s_Why = "headers differ (" + s_Ex.Message + ")";
                        }
                        s_Clashes.Add($"{s_Key}: {s_Why}");
                        break;
                    }
                }
            }

            // ...and a chunk the game also ships must be the same slice of the same bytes.
            foreach (var (s_Id, s_Chunk) in s_Mounter.GetChunks())
            {
                var s_Mine = s_Chunk.Variants.Where(p_V => Ours(p_V)).ToList();
                // A whole copy (from offset 0) holds every slice a level ships of it: a level keeping only the low
                // mips' tail is the usual shape, not a clash.
                if (s_Mine.Count == 0 || s_Mine.Any(p_M => Slice(p_M).StartsWith("offset 0 ", StringComparison.Ordinal)))
                    continue;
                foreach (var s_Game in s_Chunk.Variants.Where(p_V => !Ours(p_V) && p_V.GetContainedBundle() != null))
                {
                    var s_Theirs = Slice(s_Game);
                    if (s_Mine.Any(p_M => Slice(p_M) == s_Theirs))
                        continue;
                    s_Clashes.Add($"chunk {s_Id}: ours {Slice(s_Mine[0])}, {s_Game.GetContainedBundle()}'s {s_Theirs}");
                    break;
                }
            }

            // Every chunk carried whole must be the game's bytes: a copy read wrong out of its source (a loose chunk
            // superbundle, an inline expansion one) ships garbage the client dies parsing.
            int s_Compared = 0;
            var s_Corrupt = new List<string>();
            foreach (var (s_Id, s_Chunk) in s_Mounter.GetChunks())
            {
                var s_Mine = s_Chunk.Variants.FirstOrDefault(p_V => Ours(p_V) && Slice(p_V).StartsWith("offset 0 ", StringComparison.Ordinal));
                var s_Game = s_Chunk.Variants.FirstOrDefault(p_V => !Ours(p_V) && Slice(p_V).StartsWith("offset 0 ", StringComparison.Ordinal));
                if (s_Mine == null || s_Game == null)
                    continue;
                ++s_Compared;
                try
                {
                    var s_A = MountedTextures.Read(s_Mine);
                    var s_B = MountedTextures.Read(s_Game);
                    if (!s_A.AsSpan().SequenceEqual(s_B))
                        s_Corrupt.Add($"chunk {s_Id}: ours {s_A.Length} bytes, {s_Game.GetContainedSuperbundle()}{(s_Game.GetContainedBundle() == null ? " (loose)" : "")} {s_B.Length} bytes, first difference at {FirstDifference(s_A, s_B)}");
                }
                catch (Exception s_Ex)
                {
                    s_Corrupt.Add($"chunk {s_Id}: unreadable ({s_Ex.GetType().Name}: {s_Ex.Message})");
                }
            }
            p_Writer.WriteLine($"{s_Compared} whole chunk(s) compared with the game's: {s_Corrupt.Count} differ.");
            foreach (var s_Line in s_Corrupt.Take(List))
                p_Writer.WriteLine($"  {s_Line}");

            p_Writer.WriteLine($"{s_Clashes.Count} texture(s) or chunk(s) that differ from the game's own copy (a level that ships it too loads both).");
            foreach (var s_Clash in s_Clashes.Take(List))
                p_Writer.WriteLine($"  {s_Clash}");

            // Every LOD of every mesh streams its own chunk; one the superbundle does not carry draws nothing (the
            // client holds the entity and shows no geometry at that LOD: the BTR-90's LOD 0 and 1, 2026-12-19).
            var s_MeshConverter = EngineInterfaceRegistry.Create<RimeLib.Mesh.IMeshConverter>(s_Mounter.GetEngineType());
            var s_MeshProblems = new List<string>();
            int s_Meshes = 0;
            foreach (var (s_Key, s_Resource) in s_Mounter.GetResources())
            {
                foreach (var s_Variant in s_Resource.Variants.Where(p_V => Ours(p_V) && p_V.GetResourceType() == ResourceType.MeshSet))
                {
                    ++s_Meshes;
                    foreach (var (s_Lod, s_Id) in s_MeshConverter.GetLodChunkIds(s_Variant))
                    {
                        if (s_Id == GUID.Empty)
                            continue;
                        if (!s_Mounter.TryGetChunk(s_Id, out var s_Chunk))
                            s_MeshProblems.Add($"{s_Key} LOD {s_Lod}: chunk {s_Id} is not mounted anywhere");
                        else if (!s_Chunk.Variants.Any(p_V => Ours(p_V)))
                            s_MeshProblems.Add($"{s_Key} LOD {s_Lod}: chunk {s_Id} is not carried (the game has it only in {Holders(s_Chunk)})");
                    }
                }
            }
            p_Writer.WriteLine($"{s_Meshes} mesh(es): {s_MeshProblems.Count} LOD chunk(s) not carried.");
            foreach (var s_Problem in s_MeshProblems.Take(List))
                p_Writer.WriteLine($"  {s_Problem}");
            foreach (var s_Problem in s_Problems.Take(List))
                p_Writer.WriteLine($"  {s_Problem}");

            // The textures the carried shader databases' shaders name. The client creates them for the shaders it
            // registers, and one the superbundle does not carry is only there if the level being played happens to
            // ship it.
            var s_Unshipped = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            int s_Named = 0;
            foreach (var (s_Key, s_Resource) in s_Mounter.GetResources())
            {
                foreach (var s_Db in s_Resource.Variants.Where(p_V => Ours(p_V) && p_V.GetResourceType() is ResourceType.IShaderDatabase or ResourceType.DxShaderDatabase))
                {
                    var s_Resolver = EngineInterfaceRegistry.Create<RimeLib.Shader.IShaderResolver>(s_Mounter.GetEngineType());
                    s_Resolver.Initialize(s_Db, s_Mounter);
                    foreach (var s_Texture in s_Resolver.GetTexturesByShader().Values.SelectMany(p_T => p_T).Distinct(StringComparer.OrdinalIgnoreCase))
                    {
                        ++s_Named;
                        var s_Where = !s_Mounter.TryGetResource(s_Texture, out var s_Tex) ? "nowhere in the game"
                            : s_Tex.Variants.Any(p_V => Ours(p_V) || Loaded(p_V)) ? null
                            : string.Join(", ", s_Tex.Variants.Select(p_V => p_V.GetContainedBundle()).Distinct().Take(3));
                        if (s_Where != null)
                        {
                            if (!s_Unshipped.TryGetValue(s_Where, out var s_Set))
                                s_Unshipped[s_Where] = s_Set = new SortedSet<string>(StringComparer.Ordinal);
                            s_Set.Add(s_Texture.ToLowerInvariant());
                        }
                    }
                }
            }

            // Partitions a built bundle carries that the level's own bundles carry too: the client and the server
            // then hold two copies of one partition, and a breakable loaded twice kills the server.
            var s_Level = (Level ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
            if (s_Level.Count > 0)
            {
                var s_PartitionConverter = EngineInterfaceRegistry.Create<RimeLib.Serialization.IPartitionConverter>(s_Mounter.GetEngineType());
                string TypeOf(string p_Name, IObjectVariant p_V)
                {
                    try
                    {
                        return s_PartitionConverter.FromPartitionObject(p_Name, p_V).PrimaryInstance?.GetType().Name ?? "?";
                    }
                    catch (Exception)
                    {
                        return "?";
                    }
                }
                var s_Dups = new SortedDictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var (s_Key, s_Partition) in s_Mounter.GetPartitions())
                {
                    var s_Theirs = s_Partition.Variants.Select(p_V => p_V.GetContainedBundle())
                        .Where(p_B => p_B != null && s_Level.Any(p_L => p_L.EndsWith('/') ? p_B.StartsWith(p_L, StringComparison.OrdinalIgnoreCase) : p_B.Equals(p_L, StringComparison.OrdinalIgnoreCase))).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                    if (s_Theirs.Count == 0)
                        continue;
                    var s_Ours = s_Partition.Variants.Where(p_V => Ours(p_V)).ToList();
                    if (s_Ours.Count == 0)
                        continue;
                    var s_PartitionName = s_Partition.OriginalName ?? s_Key;
                    var s_Type = TypeOf(s_PartitionName, s_Ours[0]);
                    foreach (var s_Mine in s_Ours.Select(p_V => p_V.GetContainedBundle() ?? "?").Distinct(StringComparer.OrdinalIgnoreCase))
                    {
                        if (!s_Dups.TryGetValue(s_Mine, out var s_List))
                            s_Dups[s_Mine] = s_List = new List<string>();
                        s_List.Add($"{s_PartitionName} ({s_Type}) also in {string.Join(", ", s_Theirs)}");
                    }
                }
                p_Writer.WriteLine($"{s_Dups.Values.Sum(p_L => p_L.Count)} partition(s) carried that the level's own bundles carry too.");
                foreach (var (s_Bundle, s_List) in s_Dups)
                {
                    p_Writer.WriteLine($"  {s_Bundle}: {s_List.Count}");
                    foreach (var s_Line in s_List.OrderBy(p_L => p_L, StringComparer.OrdinalIgnoreCase))
                        p_Writer.WriteLine($"    DUP {s_Line}");
                }
            }

            var s_Missing = s_Unshipped.Values.Sum(p_S => p_S.Count);
            p_Writer.WriteLine($"{s_Named} texture(s) named by the carried shader databases: {s_Missing} not carried.");
            foreach (var (s_Where, s_Set) in s_Unshipped.OrderByDescending(p_W => p_W.Value.Count).Take(List))
                p_Writer.WriteLine($"  {s_Set.Count} only in {s_Where}: {string.Join(" ", s_Set.Take(4))}{(s_Set.Count > 4 ? " ..." : "")}");
            return s_Problems.Count == 0 && s_Missing == 0 && s_MeshProblems.Count == 0 && s_Corrupt.Count == 0;
        }

        private static readonly HashSet<TexturePixelFormat> s_BlockCompressed = new()
        {
            TexturePixelFormat.Dxt1, TexturePixelFormat.Dxt1A, TexturePixelFormat.Dxt3, TexturePixelFormat.Dxt5, TexturePixelFormat.Dxt5A,
            TexturePixelFormat.Dxn, TexturePixelFormat.Bc7, TexturePixelFormat.NormalDxn, TexturePixelFormat.NormalDxt1,
            TexturePixelFormat.NormalDxt5, TexturePixelFormat.NormalDxt5Rga,
        };

        /// <summary>The first tail size the engine would create that D3D refuses, streaming up from one mip.</summary>
        private static string? TailProblem(TextureImage p_Image)
        {
            for (var n = 1; n <= p_Image.MipCount; n++)
            {
                int s_W = p_Image.Width >> (p_Image.MipCount - n), s_H = p_Image.Height >> (p_Image.MipCount - n);
                if (s_W < 1 || s_H < 1 || (s_BlockCompressed.Contains(p_Image.Format) && (s_W % 4 != 0 || s_H % 4 != 0)))
                    return $"{n} mip(s) make a {s_W}x{s_H} {p_Image.Format} texture";
            }
            return null;
        }

        private static int FirstDifference(byte[] p_A, byte[] p_B)
        {
            var s_N = System.Math.Min(p_A.Length, p_B.Length);
            for (var i = 0; i < s_N; i++)
                if (p_A[i] != p_B[i])
                    return i;
            return s_N;
        }

        /// <summary>A chunk variant's slice of its payload, as far as the variant's kind reports it.</summary>
        private static string Slice(IChunkVariant p_V)
        {
            static string Of(Func<uint> p_Get)
            {
                try { return p_Get().ToString(); }
                catch (NotImplementedException) { return "?"; }
            }

            return $"offset {Of(p_V.GetLogicalOffset)} size {Of(p_V.GetLogicalSize)} range {Of(p_V.GetRangeStart)}-{Of(p_V.GetRangeEnd)}";
        }

        /// <summary>Where the game keeps a chunk: its superbundles, and whether in a bundle or loose in the superbundle.</summary>
        private static string Holders(IMountedObject<IChunkVariant> p_Chunk) =>
            string.Join(", ", p_Chunk.Variants.Select(p_V => p_V.GetContainedSuperbundle() + (p_V.GetContainedBundle() == null ? " (loose)" : "")).Distinct().Take(4));

        private static string? Check(IEngineMounter p_Mounter, ITextureCodec p_Codec, string p_Name, IResourceVariant p_Variant,
            Func<IObjectVariant, bool> p_Ours)
        {
            TextureImage s_Image;
            try
            {
                s_Image = p_Codec.Decode(p_Name, MountedTextures.Read(p_Variant), Array.Empty<byte>());
            }
            catch (Exception s_Ex)
            {
                return "header: " + s_Ex.Message;
            }

            var s_Shape = $"{s_Image.Format} {s_Image.Width}x{s_Image.Height}x{s_Image.Depth}, {s_Image.SliceCount} slice(s), {s_Image.MipCount} mip(s) from {s_Image.MipBaseIndex}";
            if (s_Image.Width <= 0 || s_Image.Height <= 0 || s_Image.Depth <= 0 || s_Image.SliceCount <= 0)
                return "empty dimension: " + s_Shape;
            var s_Largest = System.Math.Max(s_Image.Width, System.Math.Max(s_Image.Height, s_Image.Depth));
            var s_MaxMips = 1 + (int)System.Math.Floor(System.Math.Log2(s_Largest));
            if (s_Image.MipCount <= 0 || s_Image.MipCount > s_MaxMips)
                return $"mip count does not fit the size (at most {s_MaxMips}): {s_Shape}";
            if (s_Image.MipBaseIndex < 0 || s_Image.MipBaseIndex >= s_Image.MipCount)
                return "mip base outside the mips: " + s_Shape;
            if (s_Image.ChunkId == GUID.Empty)
                return null;

            if (!p_Mounter.TryGetChunk(s_Image.ChunkId, out var s_Chunk))
                return $"chunk {s_Image.ChunkId} is not mounted anywhere: {s_Shape}";

            // The copy this superbundle carries is the one the client streams when it has one.
            var s_Own = s_Chunk.Variants.Where(p_V => p_Ours(p_V)).ToList();
            if (s_Own.Count == 0)
                return $"chunk {s_Image.ChunkId} is not carried (the game has it only in {Holders(s_Chunk)}): {s_Shape}";
            var s_Whole = s_Own.FirstOrDefault(p_V => p_V.GetLogicalOffset() == 0) ?? s_Own.FirstOrDefault()
                ?? MountedTextures.WholeChunk(p_Mounter, s_Image.ChunkId);
            long s_Size;
            try
            {
                using var s_Reader = s_Whole.GetReader();
                s_Size = s_Reader.Length;
            }
            catch (Exception s_Ex)
            {
                return $"chunk {s_Image.ChunkId} unreadable ({s_Ex.Message}): {s_Shape}";
            }

            var s_Want = p_Codec.ChunkSize(s_Image);
            if (s_Whole.GetLogicalOffset() == 0 && s_Size != s_Want)
                return $"chunk {s_Image.ChunkId} ({(s_Own.Count > 0 ? "ours" : "the game's")}) is {s_Size} bytes, the header gives {s_Want}: {s_Shape}";

            // The engine force-loads a texture from its base mip only when the bundle's chunkMeta has a record for
            // it (h32 = the texture's name hash). Without one it streams up from the smallest tail mip, taking
            // width >> (mips - n) unclamped: 0 for a non-square texture, under 4 for a block-compressed one, and
            // CreateTexture2D refuses it (E_INVALIDARG; hidden while the chunk could not be read at all).
            var s_NameHash = (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
            if (!s_Own.Any(p_C => p_C.GetAssetNameHash() == s_NameHash))
            {
                var s_Tail = TailProblem(s_Image);
                return $"chunk {s_Image.ChunkId} has no chunkMeta record for it (h32 {(uint)s_NameHash:X8}; ours carry {string.Join(", ", s_Own.Select(p_C => p_C.GetAssetNameHash() is { } h ? ((uint)h).ToString("X8") : "none").Distinct())}), so it streams up from its tail{(s_Tail != null ? ": " + s_Tail : "")}: {s_Shape}; game copies: {string.Join("; ", s_Chunk.Variants.Where(p_V => !p_Ours(p_V)).Select(p_V => $"{p_V.GetContainedSuperbundle()}/{p_V.GetContainedBundle() ?? "(loose)"} h32 {(p_V.GetAssetNameHash() is { } h ? ((uint)h).ToString("X8") : "none")}").Take(6))}";
            }

            foreach (var s_Copy in s_Own)
            {
                if (s_Copy.TryGetMeta(out var s_Meta) && s_Meta.TryGetByKey<DbObject>("meta", out var s_Inner)
                    && s_Inner!.Value.TryGetByKey<int>("firstMip", out var s_Mip) && s_Mip!.Value != s_Image.MipBaseIndex)
                    return $"chunkMeta firstMip {s_Mip.Value} where the header's mip base is {s_Image.MipBaseIndex}: {s_Shape}";
            }

            return null;
        }
    }
}
