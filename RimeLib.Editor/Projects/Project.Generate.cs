using RimeLib.Modding;

namespace RimeLib.Editor.Projects;

public sealed partial class Project
{
    /// <summary>
    /// The project's saved changes, every group, as one patch (made in memory, nothing written; group versions are
    /// unchanged): what Build → Generate Level… generates from when it generates from the project. Saves first.
    /// </summary>
    public RimePatch PatchOfProject(ProjectGameEntry p_Entry)
    {
        SaveForExport(p_Entry);
        var s_Source = ExportSource.FromStore(StoreOf(p_Entry));
        var s_Groups = s_Source.Groups.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Items = PatchExporter.Plan(s_Source, s_Groups).Closure;
        var s_Used = File.Groups.Where(p_G => s_Items.Any(p_I => string.Equals(p_I.Group, p_G.Name, StringComparison.OrdinalIgnoreCase))).ToList();
        return PatchExporter.Build(s_Source, s_Items, new RimePatchManifest
        {
            Id = Name,
            Name = Name,
            Version = System.Math.Max(1, s_Used.Select(p_G => p_G.Version).DefaultIfEmpty(0).Max()),
            Engine = p_Entry.Game.Engine,
            Game = p_Entry.Game.GameName,
            Fingerprint = p_Entry.Game.Fingerprint ?? p_Entry.CurrentFingerprint,
            Groups = s_Items.Select(p_I => p_I.Group).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList(),
            CopyOutsideChanges = File.Build.CopyOutsideChanges,
        });
    }

    /// <summary>
    /// Build → Generate Level…: the level generated whole from the game on this machine plus <paramref name="p_Patches"/>
    /// (in load order), or the project's own changes when none are given (<see cref="PatchOfProject"/>). The game is
    /// mounted afresh, as the headless generator does, so the same patches give the same bytes from either.
    /// </summary>
    public Task<LevelGenerationResult> GenerateLevelAsync(ProjectGameEntry p_Entry, string p_Superbundle, string p_OutputFolder, bool p_Cas,
        IReadOnlyList<RimePatch>? p_Patches = null, IProgress<string>? p_Progress = null)
    {
        var s_Game = p_Entry.UserState.Path ?? throw new InvalidOperationException($"{p_Entry.Game.Name} isn't located on this machine.");
        IReadOnlyList<RimePatch> s_Patches = p_Patches ?? [PatchOfProject(p_Entry)];
        return LevelGenerator.GenerateFromGameAsync(s_Game, p_Entry.Game.Engine, p_Entry.Game.GameName,
            new LevelGenerationRequest(p_Superbundle, s_Patches, p_OutputFolder) { Cas = p_Cas }, p_Progress);
    }
}
