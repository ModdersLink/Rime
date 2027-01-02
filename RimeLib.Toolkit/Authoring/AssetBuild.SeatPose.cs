using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// The new pose of a soldier in a seat, for each pose number of the game that it can have. Id names this build and its game
/// paths. A level keeps the builds it loaded, so every build needs an id of its own. The server sets the last two:
/// Folder holds the Actions, and Configuration is the bundle of the game configuration, which has the animations of soldiers.
/// </summary>
public sealed record SeatPoseRequest(string Id, SeatPoseNumber[] Numbers, string? Folder, string? Configuration = null);

/// <summary>The motions that the game plays for a pose number.</summary>
public sealed record SeatPoseNumber(int Number, SeatPoseMotion[] Motions);

/// <summary>
/// The name of the clip controller to fill, the file with the Blender Action and <see cref="SeatPose.Place"/> as x, y and z.
/// </summary>
public sealed record SeatPoseMotion(string Controller, string Action, float[]? Place);

/// <summary>
/// The superbundle has a bundle for each number, with the name of the superbundle, "_" and the number. A soldier has the pose
/// after one of them is loaded, on a level where no loaded vehicle uses the number.
/// </summary>
public sealed record SeatPoseReport(string Id, string Superbundle, IReadOnlyList<string> Files, IReadOnlyList<string> Warnings);

/// <summary>Configuration as in <see cref="SeatPoseRequest"/>.</summary>
public sealed record SeatPosesRequest(string? Configuration = null);

/// <summary>The poses that the vehicles of the level have, for Blender. <see cref="Version"/> is <see cref="WeaponReference.CurrentVersion"/>.</summary>
public sealed record SeatPosesReport(int Version, IReadOnlyList<StockSeatPose> Poses);

public static partial class AssetBuild
{
    static void MountConfiguration(IEngineMounter p_Mounter, string? p_Configuration)
    {
        if (p_Configuration != null && !p_Mounter.GetMountedBundles().Contains(BundleNames.Engine(p_Configuration)))
            p_Mounter.MountBundle(BundleNames.Engine(p_Configuration)).Wait();
    }

    public static SeatPosesReport SeatPoses(SeatPosesRequest p_Request, ISeatPoseBuilder p_Builder, IEngineMounter p_Mounter)
    {
        MountConfiguration(p_Mounter, p_Request.Configuration);
        return new SeatPosesReport(WeaponReference.CurrentVersion, p_Builder.Read(p_Mounter));
    }

    /// <summary>Builds the pose of a soldier in a seat into a verified superbundle.</summary>
    public static SeatPoseReport SeatPose(SeatPoseRequest p_Request, ISeatPoseBuilder p_Builder, IEngineMounter p_Mounter, string p_Output)
    {
        RequireBuildId(p_Request.Id, "pose", "id");
        if (p_Request.Numbers is not { Length: > 0 } || p_Request.Numbers.Any(p_Number => p_Number.Motions is not { Length: > 0 }))
            throw new BuildException(BuildError.InvalidInput, "The request needs a pose number, and each number at least one motion.", Field: "numbers");
        if (p_Request.Numbers.DistinctBy(p_Number => p_Number.Number).Count() < p_Request.Numbers.Length)
            throw new BuildException(BuildError.InvalidInput, "The request has a pose number twice.", Field: "numbers");

        MountConfiguration(p_Mounter, p_Request.Configuration);

        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(RequireAuthoring(p_Mounter));
        var s_Actions = p_Request.Numbers.SelectMany(p_Number => p_Number.Motions).Select(p_Motion => p_Motion.Action).Distinct()
            .ToDictionary(p_Action => p_Action, p_Action => ReadAction(p_Request.Folder, new WeaponMotionChoice("", p_Action)));
        var s_Banks = p_Builder.Build(p_Mounter, p_Request.Numbers.Select(p_Number => p_Number.Motions.Select(p_Motion => new SeatPose(
            s_Actions[p_Motion.Action] with { Controller = p_Motion.Controller }, p_Motion.Place is { } s_Place ? new Vector3(s_Place) : Vector3.Zero)).ToList()).ToList());

        var s_Id = "seatposes/" + p_Request.Id;
        var s_Name = AssetIds.Bundle(s_Id);
        var s_Bundles = p_Request.Numbers.Zip(s_Banks, (p_Number, p_Bank) => BundleBuilder.Create($"{s_Name}_{p_Number.Number}")
            .WithResource(new ResourceData($"{s_Id}/{p_Number.Number}", ResourceType.AssetBank, p_Bank, new byte[16]))).ToList();
        var s_Superbundle = SuperbundleBuilder.Create(p_Mounter.GetEngineType(), s_Name).WithBundles(s_Bundles.Select(p_Bundle => p_Bundle.Build()).ToArray());
        var (s_File, s_Warnings) = WriteVerified(s_Superbundle, p_Mounter, s_Name, p_Output,
            p_Path => s_Bundles.ForEach(p_Bundle => s_Partitions.Verify(p_Mounter, p_Path, p_Bundle, null, null, null, [], [])));

        return new SeatPoseReport(p_Request.Id, s_Name, [s_File + ".sb", s_File + ".toc"], s_Warnings);
    }
}
