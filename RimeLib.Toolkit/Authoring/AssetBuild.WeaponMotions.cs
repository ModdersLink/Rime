using System.Text.Json;
using System.Text.Json.Serialization;
using RimeLib.Animation;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Json;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// The new motions of a weapon. Id names this build and its game paths. A level keeps the builds it loaded, so every build
/// needs an id of its own. Weapon is the inspect_animation request of the weapon whose motions these replace. Unlock is the
/// instance of the weapon's unlock, which motions with sounds need. Folder holds the Actions, the server sets it.
/// </summary>
public sealed record WeaponMotionRequest(string Id, AnimationInspectionRequest Weapon, WeaponMotionChoice[] Motions, string? Folder, string? Unlock = null);

/// <summary>
/// The clip controller node to replace, and the file with the Blender Action that plays in its place. Several Actions for one
/// controller are its versions by loaded rounds.
/// </summary>
public sealed record WeaponMotionChoice(string Controller, string Action);

/// <summary>
/// The bundle with the motions, and the animation package asset that the weapon's AnimationData refers to. The refused
/// motions are not in the bundle. MotionBuilder is <see cref="IWeaponMotionBuilder.Version"/>.
/// </summary>
public sealed record WeaponMotionReport(string Id, string Bundle, AssetReference Package, IReadOnlyList<WeaponMotionSummary> Motions,
    IReadOnlyList<RefusedMotion> Refused, IReadOnlyList<string> Files, IReadOnlyList<string> Warnings, int MotionBuilder);

public static partial class AssetBuild
{
    /// <summary>Builds the motions of a weapon into a verified superbundle.</summary>
    public static WeaponMotionReport WeaponMotions(WeaponMotionRequest p_Request, IWeaponMotionBuilder p_Builder, IEngineMounter p_Mounter, string p_Output)
    {
        RequireBuildId(p_Request.Id, "motion", "id");
        if (p_Request.Weapon is null || p_Request.Motions is not { Length: > 0 })
            throw new BuildException(BuildError.InvalidInput, "The request needs a weapon and at least one motion.", Field: "motions");

        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(RequireAuthoring(p_Mounter));
        var s_Actions = p_Request.Motions.Select(p_Motion => Task.Run(() => ReadAction(p_Request.Folder, p_Motion))).ToList();
        var s_Motions = p_Builder.Build(p_Mounter, p_Request.Weapon, p_Request.Unlock, s_Actions.Select(p_Action => p_Action.GetAwaiter().GetResult()).ToList(),
            s_Partitions.UnusedWeaponJoints(p_Mounter, p_Request.Weapon.Subject));

        var s_Id = "weaponmotions/" + p_Request.Id;
        var (s_Partition, s_Package, s_Bank) = s_Partitions.AnimationPackage(s_Id, s_Id, s_Motions.Bank);

        var s_Name = AssetIds.Bundle(s_Id);
        var s_Bundle = BundleBuilder.Create(s_Name).WithResource(s_Bank).WithPartition(s_Partition);
        var (s_File, s_Warnings) = WriteVerified(p_Mounter, s_Bundle, s_Name, p_Output,
            p_Path => s_Partitions.Verify(p_Mounter, p_Path, s_Bundle, null, null, null, [], []));

        return new WeaponMotionReport(p_Request.Id, s_Name, s_Package, s_Motions.Motions, s_Motions.Refused, [s_File + ".sb", s_File + ".toc"], [..s_Motions.Warnings, ..s_Warnings],
            IWeaponMotionBuilder.Version);
    }

    /// <summary>An Action as the Blender add-on sends it (blender-export.md). Only these fields matter here.</summary>
    sealed record BlenderAction(string Id, string Name, int Frames, float Rate, string[] Joints,
        [property: JsonConverter(typeof(NumberArrayJsonConverter<float>))] float[] Samples, [property: JsonConverter(typeof(NumberArrayJsonConverter<float>))] float[]? Base,
        MotionMarker[]? Markers, int? Rounds);

    static WeaponMotion ReadAction(string? p_Folder, WeaponMotionChoice p_Motion)
    {
        var s_Path = StoredFile.Find(p_Folder, p_Motion.Action, "motions", "The request names no motion.",
            "A motion of this project is missing on the server. Send it from Blender again.");

        BlenderAction? s_Action;
        try
        {
            s_Action = JsonSerializer.Deserialize<BlenderAction>(File.ReadAllText(s_Path), JsonSerializerOptions.Web);
        }
        catch (JsonException)
        {
            s_Action = null;
        }

        if (s_Action is not { Id: not null, Name: not null, Joints: not null, Samples: not null })
            throw new BuildException(BuildError.InvalidInput, "This is not a motion from Blender.", Field: "motions");

        return new WeaponMotion(s_Action.Id, s_Action.Name, p_Motion.Controller, s_Action.Frames, s_Action.Rate, s_Action.Joints, s_Action.Samples, s_Action.Base,
            s_Action.Markers, s_Action.Rounds);
    }
}
