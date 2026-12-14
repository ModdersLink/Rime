using System.Numerics;
using RimeLib.Content.Mounting;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite.Core;
using RimeLib.Havok;
using RimeLib.Serialization;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;

namespace RimeLib.Editor.Levels;

/// <summary>A game session as the level walker's source: partitions through its cache, sub-worlds mounted through it.</summary>
public sealed class SessionLevelSource(GameSession p_Session) : ILevelSource
{
    public DatabasePartitionBase? PartitionByGuid(GUID p_Partition) =>
        p_Session.Mounter.TryGetPartitionByGuid(p_Partition, out var s_Name, out var s_Mounted)
            ? p_Session.GetPartition(s_Name, s_Mounted.FirstVariant)
            : null;

    // Data names partitions with their case (Levels/MP_001/Conquest); the game lists them lowercase.
    public DatabasePartitionBase? PartitionByName(string p_Name) =>
        p_Session.TryGetPartition(p_Name) ?? p_Session.TryGetPartition(p_Name.ToLowerInvariant());

    public bool MountBundle(string p_Bundle, CancellationToken p_Cancel)
    {
        // Sub-worlds name their bundle without the platform folder and with its case (Levels/MP_001/Conquest).
        if (p_Session.Assets.FindBundle(p_Bundle) is not { } s_Bundle)
            return false;

        try
        {
            p_Session.MountBundleAsync(s_Bundle, p_Cancel).GetAwaiter().GetResult();
            return true;
        }
        catch (Exception s_Ex) when (s_Ex is not OperationCanceledException)
        {
            return false;
        }
    }

    public IReadOnlyList<(Vector4 Rotation, Vector3 Position)>? PhysicsTransforms(string p_Resource, out string? p_Problem)
    {
        p_Problem = null;
        if (p_Session.GetEngineInterface<IHavokConverter>() is not { } s_Havok)
        {
            p_Problem = $"{p_Session.Engine} has no Havok reader";
            return null;
        }

        if (!p_Session.Mounter.TryGetResource(p_Resource.ToLowerInvariant(), out var s_Resource)
            && !p_Session.Mounter.TryGetResource(p_Resource, out s_Resource))
        {
            p_Problem = "the resource isn't mounted";
            return null;
        }

        try
        {
            return s_Havok.GetTransforms(s_Resource.FirstVariant, p_Session.Mounter).Select(p_T => (p_T.Rotation, p_T.Position)).ToList();
        }
        catch (Exception s_Ex)
        {
            p_Problem = s_Ex.Message;
            return null;
        }
    }
}
