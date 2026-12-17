using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization;
using RimeLib.Toolkit.Building;

namespace RimeLib.Modding;

/// <summary>What to generate: a level (its superbundle), the patches in load order, where to, and CAS or not.</summary>
public sealed record LevelGenerationRequest(string Superbundle, IReadOnlyList<RimePatch> Patches, string OutputFolder)
{
    /// <summary>A CAS superbundle (refers to the game's CAS data) rather than non-CAS (everything inline).</summary>
    public bool Cas { get; init; }

    /// <summary>The level's main bundle; none for the bundle named like the superbundle without its first folder (<c>levels/mp_001/mp_001</c>).</summary>
    public string? MainBundle { get; init; }
}

/// <summary>What generating a level did.</summary>
public sealed class LevelGenerationResult
{
    public required PatchApplyResult Applied { get; init; }

    /// <summary>What the generator itself refused or couldn't copy (changes outside the level, a bundle not in it, …).</summary>
    public List<string> Problems { get; } = new();

    /// <summary>The builder's warnings.</summary>
    public List<string> Warnings { get; } = new();

    /// <summary>The written <c>.sb</c> (its <c>.toc</c> is next to it); none when nothing was written.</summary>
    public string? SuperbundlePath { get; set; }

    public int Bundles { get; set; }

    /// <summary>Partitions written from the patches: patched, added, or copied into the main bundle.</summary>
    public int PartitionsWritten { get; set; }

    public bool HasErrors => Applied.HasErrors || Problems.Count > 0;
}

/// <summary>
/// Generates a whole level from the game's own files plus patches (phase 8, decided 2026-12-14): every bundle of the
/// level's superbundle is rebuilt as the game ships it (<see cref="BundleCloner"/>), with patched partitions in place
/// of the originals, removed ones left out and added ones in their bundle, and written as one superbundle under the
/// level's own name. The game's files are only read.
/// </summary>
/// <remarks>
/// <para>A patch that changes a partition the level's superbundle doesn't ship has that change refused (reported, not
/// applied), unless the patch's manifest allows <see cref="RimePatchManifest.CopyOutsideChanges"/>: then the patched
/// partition is copied into the level's main bundle. Removing such a partition is always refused.</para>
/// <para>Deterministic: the same game files and patches give the same bytes. Patches apply in the order given,
/// bundles are written in the superbundle's order and partitions in each bundle's, and added ones by name.</para>
/// </remarks>
public static class LevelGenerator
{
    /// <summary>
    /// Generates from the game in <paramref name="p_GameFolder"/>, mounted afresh, with its game's EBX types
    /// (<see cref="GameTypeLoading.For"/>): what both the headless generator and the editor call, so the same inputs give
    /// the same bytes from either.
    /// </summary>
    /// <param name="p_GameName">The game's internal name (Warsaw); null takes the one the patches state. One of them must name it.</param>
    public static async Task<LevelGenerationResult> GenerateFromGameAsync(string p_GameFolder, EngineType p_Engine, string? p_GameName,
        LevelGenerationRequest p_Request, IProgress<string>? p_Progress = null)
    {
        var s_Game = Path.GetFullPath(p_GameFolder);
        var s_Output = Path.GetFullPath(p_Request.OutputFolder);
        if ((s_Output + Path.DirectorySeparatorChar).StartsWith(s_Game.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("The output folder is inside the game's folder; the game's files are never written. Pick another folder.", nameof(p_Request));
        var s_Wrong = p_Request.Patches.FirstOrDefault(p_P => p_P.Manifest.Engine != p_Engine);
        if (s_Wrong is not null)
            throw new ArgumentException($"{s_Wrong.Manifest.Id} is for {s_Wrong.Manifest.Engine}, not {p_Engine}.", nameof(p_Request));
        p_GameName = GameOf(p_GameName, p_Request.Patches);
        if (!RimeLib.Utils.AssemblyUtils.LoadEngine(p_Engine))
            throw new NotSupportedException($"The {p_Engine} engine is not supported, or its support files are missing.");

        var s_Types = GameTypeLoading.For(p_Engine, p_GameName);
        var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Engine);
        p_Progress?.Report("Mounting the game");
        await s_Mounter.Mount(s_Game, false, p_Engine).ConfigureAwait(false);
        return await GenerateAsync(s_Mounter, s_Types, GameFingerprint.Compute(s_Game), p_Request with { OutputFolder = s_Output }, p_Progress).ConfigureAwait(false);
    }

    /// <summary>
    /// The game to generate for: the one named, else the one the patches state. Patches stating another game, or
    /// games that differ, are refused.
    /// </summary>
    public static string? GameOf(string? p_GameName, IEnumerable<RimePatch> p_Patches)
    {
        var s_Game = string.IsNullOrWhiteSpace(p_GameName) ? null : p_GameName.Trim();
        foreach (var s_Patch in p_Patches)
        {
            if (s_Patch.Manifest.Game is not { } s_Stated)
                continue;
            if (s_Game != null && !string.Equals(s_Game, s_Stated, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"{s_Patch.Manifest.Id} is for {s_Stated}, not {s_Game}.", nameof(p_Patches));
            s_Game ??= s_Stated;
        }

        return s_Game;
    }

    public static async Task<LevelGenerationResult> GenerateAsync(IEngineMounter p_Mounter, IContainerTypeResolver p_Types, string? p_Fingerprint,
        LevelGenerationRequest p_Request, IProgress<string>? p_Progress = null)
    {
        var s_Engine = p_Mounter.GetEngineType();
        var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_Engine);
        var s_Generator = EngineInterfaceRegistry.Create<IPartitionGenerator>(s_Engine);

        p_Progress?.Report($"Mounting {p_Request.Superbundle}");
        await p_Mounter.MountSuperbundle(p_Request.Superbundle, true).ConfigureAwait(false);
        var s_Bundles = p_Mounter.GetBundlesInSuperbundle(p_Request.Superbundle).ToList();
        if (s_Bundles.Count == 0)
            throw new InvalidOperationException($"{p_Request.Superbundle} has no bundles (is it a level superbundle of this game?).");
        var s_Main = p_Request.MainBundle ?? MainBundleOf(p_Request.Superbundle, s_Bundles);

        // What the level ships: partition → the bundles holding it.
        var s_InLevel = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Bundle in s_Bundles)
        {
            foreach (var s_Name in p_Mounter.GetPartitionsInBundle(s_Bundle))
            {
                if (!s_InLevel.TryGetValue(s_Name, out var s_List))
                    s_InLevel[s_Name] = s_List = new();
                s_List.Add(s_Bundle);
            }
        }

        // Changes outside the level: refused, or (if the patch allows it) the rest of the game is mounted to read them.
        var s_Problems = new List<string>();
        var s_Patches = p_Request.Patches.Select(p_P => WithoutOutsideChanges(p_P, s_InLevel.ContainsKey, s_Problems)).ToList();
        var s_Outside = s_Patches.SelectMany(p_P => p_P.Changes.Keys).Where(p_N => !s_InLevel.ContainsKey(p_N)).ToList();
        if (s_Outside.Any(p_N => !p_Mounter.TryGetPartition(p_N, out _)))
        {
            p_Progress?.Report("Mounting the rest of the game (patches change partitions outside the level)");
            foreach (var s_Superbundle in p_Mounter.GetAvailableSuperbundles().Order(StringComparer.Ordinal))
                await p_Mounter.MountSuperbundle(s_Superbundle, true).ConfigureAwait(false);
        }

        p_Progress?.Report("Applying patches");
        DatabasePartitionBase? ParseGame(string p_Name) =>
            p_Mounter.TryGetPartition(p_Name, out var s_Mounted) ? s_Converter.FromPartitionObject(p_Name, s_Mounted.FirstVariant, p_Types) : null;
        DatabasePartitionBase ReadAdded(string p_Name, string p_Json)
        {
            var s_Partition = s_Converter.FromJsonStream(new StringReader(p_Json), p_Types);
            s_Partition.Name = p_Name;
            return s_Partition;
        }

        var s_Applied = new PatchApplier(s_Engine, ParseGame, ReadAdded, p_Types, p_Fingerprint).Apply(s_Patches);
        var s_Result = new LevelGenerationResult { Applied = s_Applied };
        s_Result.Problems.AddRange(s_Problems);

        byte[] Write(DatabasePartitionBase p_Partition)
        {
            var s_Stream = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Stream, Endianness.LittleEndian, false))
                s_Generator.Generate(p_Partition, s_Writer);
            return s_Stream.ToArray();
        }

        // Per bundle: partitions replaced (patched) or left out (removed), and partitions added to it.
        var s_Replace = s_Bundles.ToDictionary(p_B => p_B, _ => new Dictionary<string, IReadableObject?>(StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
        var s_Add = s_Bundles.ToDictionary(p_B => p_B, _ => new SortedDictionary<string, IReadableObject>(StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
        foreach (var (s_Name, s_Partition) in s_Applied.Patched.OrderBy(p_P => p_P.Key, StringComparer.OrdinalIgnoreCase))
        {
            var s_Bytes = new MemoryObject(Write(s_Partition));
            if (s_InLevel.TryGetValue(s_Name, out var s_Holders))
            {
                foreach (var s_Bundle in s_Holders)
                    s_Replace[s_Bundle][s_Name] = s_Bytes;
            }
            else
            {
                // Allowed by its patch (the others were refused above): loads with the level, from its main bundle.
                s_Add[s_Main][OriginalName(p_Mounter, s_Name)] = s_Bytes;
            }

            s_Result.PartitionsWritten++;
        }

        foreach (var s_Name in s_Applied.Removed.Keys)
        {
            foreach (var s_Bundle in s_InLevel[s_Name])
                s_Replace[s_Bundle][s_Name] = null;
        }

        foreach (var (s_Name, s_Added) in s_Applied.Added.OrderBy(p_A => p_A.Key, StringComparer.OrdinalIgnoreCase))
        {
            var s_Bundle = s_Added.Bundle is null ? s_Main : s_Bundles.FirstOrDefault(p_B => string.Equals(p_B, s_Added.Bundle, StringComparison.OrdinalIgnoreCase));
            if (s_Bundle is null)
            {
                s_Result.Problems.Add($"{s_Added.Patch}: {s_Name} is placed in {s_Added.Bundle}, which isn't a bundle of {p_Request.Superbundle}; not added.");
                continue;
            }

            s_Add[s_Bundle][s_Added.Partition.Name] = new MemoryObject(Write(s_Added.Partition));
            s_Result.PartitionsWritten++;
        }

        p_Progress?.Report($"Building {s_Bundles.Count} bundles");
        // Named and written as the game's toc spells it (Win32/Levels/MP_001/MP_001), as the game's files are.
        var s_OriginalName = p_Mounter.GetSuperbundleOriginalName(p_Request.Superbundle);
        var s_Builder = SuperbundleBuilder.Create(s_Engine, s_OriginalName, p_Request.Cas);
        if (!p_Request.Cas)
            s_Builder.WithTag(TagOf(p_Request, p_Fingerprint));
        foreach (var s_Bundle in s_Bundles)
        {
            var s_BundleBuilder = BundleBuilder.Create(s_Bundle);
            var s_CloneProblems = new List<string>();
            if (!BundleCloner.CloneInto(p_Mounter, s_Bundle, s_BundleBuilder, s_CloneProblems, s_Replace[s_Bundle]))
                s_Result.Problems.AddRange(s_CloneProblems.Select(p_P => $"{s_Bundle}: {p_P}"));
            else
                s_Result.Warnings.AddRange(s_CloneProblems.Select(p_P => $"{s_Bundle}: {p_P}"));
            foreach (var (s_Name, s_Object) in s_Add[s_Bundle])
                s_BundleBuilder.WithPartition(s_Name, s_Object);
            // Named in the toc as the game's toc spells it (Win32/levels/…), so an unpatched level's toc is the game's own.
            s_Builder.WithBundle(s_BundleBuilder.Build(), p_Mounter.GetBundleOriginalName(p_Request.Superbundle, s_Bundle));
        }

        AddSuperbundleChunks(p_Mounter, p_Request, s_Builder, s_Result);
        s_Result.Bundles = s_Bundles.Count;

        p_Progress?.Report("Writing");
        s_Result.Warnings.AddRange(SuperbundleOutput.Write(s_Builder, p_Request.OutputFolder, s_OriginalName, p_Request.Cas ? p_Mounter : null));
        s_Result.SuperbundlePath = Path.Join(p_Request.OutputFolder, s_OriginalName) + ".sb";
        return s_Result;
    }

    /// <summary>The bundle named like the superbundle without its first folder: <c>win32/levels/mp_001/mp_001</c> → <c>levels/mp_001/mp_001</c>.</summary>
    public static string MainBundleOf(string p_Superbundle, IReadOnlyCollection<string> p_Bundles)
    {
        var s_Slash = p_Superbundle.IndexOf('/');
        var s_Wanted = s_Slash >= 0 ? p_Superbundle[(s_Slash + 1)..] : p_Superbundle;
        return p_Bundles.FirstOrDefault(p_B => string.Equals(p_B, s_Wanted, StringComparison.OrdinalIgnoreCase))
               ?? p_Bundles.FirstOrDefault(p_B => p_B.EndsWith("/" + Path.GetFileName(s_Wanted), StringComparison.OrdinalIgnoreCase))
               ?? throw new InvalidOperationException($"{p_Superbundle} has no bundle named {s_Wanted}: name its main bundle.");
    }

    /// <summary>
    /// The patch without its changes to partitions the level doesn't ship, each refused and reported, unless the patch
    /// allows copying them into the level. Removing a partition the level doesn't ship is always refused.
    /// </summary>
    public static RimePatch WithoutOutsideChanges(RimePatch p_Patch, Func<string, bool> p_InLevel, ICollection<string> p_Problems)
    {
        var s_Id = p_Patch.Manifest.Id;
        var s_Outside = p_Patch.Changes.Keys.Where(p_N => !p_InLevel(p_N) && !p_Patch.Added.ContainsKey(p_N)).ToList();
        var s_Removed = p_Patch.Removed.Keys.Where(p_N => !p_InLevel(p_N)).ToList();
        if (s_Removed.Count == 0 && (s_Outside.Count == 0 || p_Patch.Manifest.CopyOutsideChanges))
            return p_Patch;

        var s_Copy = new RimePatch { Manifest = p_Patch.Manifest };
        foreach (var (s_Name, s_Changes) in p_Patch.Changes)
        {
            if (p_Patch.Manifest.CopyOutsideChanges || !s_Outside.Contains(s_Name, StringComparer.OrdinalIgnoreCase))
                s_Copy.Changes[s_Name] = s_Changes;
            else
                p_Problems.Add($"{s_Id}: changes {s_Name}, which the level doesn't ship; refused ({s_Changes.Entries.Count} entries). " +
                               "Allow copying changes outside the level into its main bundle to keep it.");
        }

        foreach (var (s_Name, s_Guid) in p_Patch.Removed)
        {
            if (s_Removed.Contains(s_Name, StringComparer.OrdinalIgnoreCase))
                p_Problems.Add($"{s_Id}: removes {s_Name}, which the level doesn't ship; refused (a level can't remove what other superbundles load).");
            else
                s_Copy.Removed[s_Name] = s_Guid;
        }

        foreach (var (s_Name, s_Json) in p_Patch.Added)
            s_Copy.Added[s_Name] = s_Json;
        foreach (var (s_Name, s_Bundle) in p_Patch.AddedBundles)
            s_Copy.AddedBundles[s_Name] = s_Bundle;
        return s_Copy;
    }

    /// <summary>
    /// The non-CAS toc's tag, from what the level is generated from (the level, the game's fingerprint and the
    /// patches' bytes), so the same inputs give the same toc.
    /// </summary>
    public static Guid TagOf(LevelGenerationRequest p_Request, string? p_Fingerprint)
    {
        using var s_Hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        void Add(string p_Text)
        {
            var s_Bytes = System.Text.Encoding.UTF8.GetBytes(p_Text);
            s_Hash.AppendData(BitConverter.GetBytes(s_Bytes.Length));
            s_Hash.AppendData(s_Bytes);
        }

        Add(p_Request.Superbundle.ToLowerInvariant());
        Add(p_Fingerprint ?? "");
        Add(p_Request.MainBundle?.ToLowerInvariant() ?? "");
        foreach (var s_Patch in p_Request.Patches)
        {
            using var s_Stream = new MemoryStream();
            s_Patch.Write(s_Stream);
            s_Hash.AppendData(BitConverter.GetBytes(s_Stream.Length));
            s_Hash.AppendData(s_Stream.ToArray());
        }

        return new Guid(s_Hash.GetHashAndReset().AsSpan(0, 16));
    }

    private static string OriginalName(IEngineMounter p_Mounter, string p_Name) =>
        p_Mounter.TryGetPartition(p_Name, out var s_Mounted) && !string.IsNullOrEmpty(s_Mounted.OriginalName) ? s_Mounted.OriginalName : p_Name;

    /// <summary>
    /// The chunks the level's superbundle carries outside any bundle. CAS: the cas-backed ones as references, the
    /// others as mounted; non-CAS: every one as mounted.
    /// </summary>
    private static void AddSuperbundleChunks(IEngineMounter p_Mounter, LevelGenerationRequest p_Request, SuperbundleBuilder p_Builder, LevelGenerationResult p_Result)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (p_Request.Cas && EngineInterfaceRegistry.IsSupported<ICasCatalogWriter>(s_Engine))
        {
            foreach (var (s_Id, s_Sha1) in EngineInterfaceRegistry.Create<ICasCatalogWriter>(s_Engine).GetTocChunks(p_Mounter, p_Request.Superbundle))
            {
                if (s_Sha1 is not null)
                    p_Builder.WithCasTocChunk(s_Id, s_Sha1);
                else
                    AddMountedChunk(s_Id);
            }

            return;
        }

        foreach (var s_Id in p_Mounter.GetChunksInSuperbundle(p_Request.Superbundle))
            AddMountedChunk(s_Id);

        void AddMountedChunk(GUID p_Id)
        {
            if (p_Mounter.TryGetChunk(p_Id, out var s_Chunk))
                p_Builder.WithChunk(p_Id, s_Chunk.Variants.FirstOrDefault(p_V => p_V.GetContainedBundle() is null && string.Equals(p_V.GetContainedSuperbundle(), p_Request.Superbundle, StringComparison.OrdinalIgnoreCase)) ?? s_Chunk.FirstVariant);
            else
                p_Result.Problems.Add($"{p_Request.Superbundle}: could not find its chunk {p_Id.ToString("D")}.");
        }
    }
}
