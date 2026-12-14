using System.Collections.Immutable;
using System.Collections;
using System.Collections.Concurrent;
using System.Numerics;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using Vector4 = System.Numerics.Vector4;
using Vector3 = System.Numerics.Vector3;

namespace RimeLib.Editor.Levels;

/// <summary>What <see cref="LevelWalker"/> reads a level from; <see cref="SessionLevelSource"/> is a game session.</summary>
public interface ILevelSource
{
    /// <summary>The parsed partition with this GUID, or null when it isn't mounted.</summary>
    DatabasePartitionBase? PartitionByGuid(GUID p_Partition);

    /// <summary>The parsed partition with this name, or null when it isn't mounted.</summary>
    DatabasePartitionBase? PartitionByName(string p_Name);

    /// <summary>Mounts a bundle (a sub-world's) so its partitions can be read; false when it can't be.</summary>
    bool MountBundle(string p_Bundle, CancellationToken p_Cancel);

    /// <summary>
    /// The transforms (rotation quaternion xyzw, position) stored in a Havok physics resource, in order; null
    /// with <paramref name="p_Problem"/> set when they can't be read.
    /// </summary>
    IReadOnlyList<(Vector4 Rotation, Vector3 Position)>? PhysicsTransforms(string p_Resource, out string? p_Problem);
}

/// <summary>
/// Walks a level the way the game assembles it: the level's objects, its world parts, prefabs and object
/// blueprints, static model groups, and the sub-worlds it includes, composing each mesh's world transform.
/// It reads fields by type and field name, not through one engine's generated classes, so it serves every
/// engine whose types use these names (BF3's and BF4's do). References are resolved through
/// <see cref="ILevelSource"/>, parsing only the partitions the level reaches.
/// </summary>
/// <remarks>
/// Transforms compose as <c>world = local × parent</c> (row vectors), which is how the old
/// <c>LevelMeshConverter</c> composes prefab children. That order is still to be confirmed against a real level.
/// </remarks>
public sealed class LevelWalker
{
    private const int c_MaxDepth = 32;

    private readonly ILevelSource m_Source;
    private readonly CancellationToken m_Cancel;
    private readonly IProgress<string>? m_Progress;
    private readonly List<LevelSubWorld> m_SubWorlds = [];
    private readonly List<LevelPlacement> m_Placements = [];
    private readonly Dictionary<string, SortedSet<string>> m_Criteria = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> m_Skipped = new();
    private readonly List<string> m_Problems = [];
    private readonly Dictionary<DatabasePartitionBase, Dictionary<DataContainerId, DataContainerBase>> m_Instances = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<object> m_Active = new(ReferenceEqualityComparer.Instance);

    private LevelWalker(ILevelSource p_Source, IProgress<string>? p_Progress, CancellationToken p_Cancel)
    {
        m_Source = p_Source;
        m_Progress = p_Progress;
        m_Cancel = p_Cancel;
    }

    /// <summary>
    /// Reads <paramref name="p_LevelPartition"/> and checks that its primary instance is a <c>LevelData</c>, so a
    /// caller can refuse a wrong partition before it closes anything. Throws with a message for the user otherwise.
    /// </summary>
    public static DatabasePartitionBase LevelPartition(ILevelSource p_Source, string p_LevelPartition)
    {
        var s_Partition = p_Source.PartitionByName(p_LevelPartition)
                          ?? throw new InvalidOperationException($"{p_LevelPartition} isn't mounted.");
        if (!Ebx.IsA(s_Partition.PrimaryInstance, "LevelData"))
            throw new InvalidOperationException(
                $"{p_LevelPartition} is a {s_Partition.PrimaryInstance.GetType().Name} partition, not a level. " +
                "Open Level in Viewports needs a level's LevelData partition.");

        return s_Partition;
    }

    /// <summary>Walks the level whose <c>LevelData</c> is the primary instance of <paramref name="p_LevelPartition"/>.</summary>
    public static LevelLayout Walk(ILevelSource p_Source, string p_LevelPartition, IProgress<string>? p_Progress = null,
        CancellationToken p_Cancel = default)
    {
        var s_Walker = new LevelWalker(p_Source, p_Progress, p_Cancel);
        var s_Partition = LevelPartition(p_Source, p_LevelPartition);

        s_Walker.m_SubWorlds.Add(new LevelSubWorld(0, s_Partition.Name, true, true, new Dictionary<string, IReadOnlyList<string>>()));
        s_Walker.WalkBlueprint(s_Partition.PrimaryInstance, s_Partition, Matrix4x4.Identity, Context.Of(0), 0);

        var s_Warnings = s_Walker.m_Problems.ToList();
        s_Warnings.AddRange(s_Walker.m_Skipped.OrderByDescending(p_Pair => p_Pair.Value).Select(p_Pair => $"{p_Pair.Value} × {p_Pair.Key}"));

        return new LevelLayout
        {
            Name = s_Partition.Name,
            SubWorlds = s_Walker.m_SubWorlds,
            Placements = s_Walker.m_Placements,
            Criteria = s_Walker.m_Criteria.ToDictionary(p_Pair => p_Pair.Key, p_Pair => (IReadOnlyList<string>)p_Pair.Value.ToList(), StringComparer.OrdinalIgnoreCase),
            Warnings = s_Warnings,
        };
    }

    /// <summary>Where the walk is: the sub-world, the world part and the blueprint path.</summary>
    private readonly record struct Context(int SubWorld, string WorldPart, string Path, ImmutableList<PlacementLink> Links, Matrix4x4 Root)
    {
        public Context Enter(string p_Name) => this with { Path = Path.Length == 0 ? p_Name : $"{Path} › {p_Name}" };

        public Context Through(PlacementLink p_Link) => this with { Links = Links.Add(p_Link) };

        /// <summary>Into a world part: placements below it are relative to its world transform.</summary>
        public Context IntoWorldPart(string p_Name, Matrix4x4 p_World) => this with { WorldPart = p_Name, Path = "", Links = [], Root = p_World };

        public static Context Of(int p_SubWorld) => new(p_SubWorld, "", "", [], Matrix4x4.Identity);
    }

    /// <summary>A blueprint (or level / world part): its objects are placed relative to <paramref name="p_World"/>.</summary>
    private void WalkBlueprint(DataContainerBase p_Blueprint, DatabasePartitionBase p_Partition, Matrix4x4 p_World, Context p_Context, int p_Depth)
    {
        m_Cancel.ThrowIfCancellationRequested();

        if (p_Depth > c_MaxDepth || !m_Active.Add(p_Blueprint))
        {
            Skip($"{Ebx.Name(p_Blueprint)} (a blueprint that contains itself, or nested over {c_MaxDepth} deep)");
            return;
        }

        try
        {
            if (Ebx.IsA(p_Blueprint, "ObjectBlueprint"))
            {
                // Reached directly (not through a reference object): it has no transform field of its own.
                return;
            }

            if (Ebx.IsA(p_Blueprint, "VehicleBlueprint") || Ebx.IsA(p_Blueprint, "SoldierBlueprint"))
            {
                Skip($"{p_Blueprint.GetType().Name} (not shown yet)");
                return;
            }

            foreach (var s_Ref in Ebx.Refs(Ebx.Field(p_Blueprint, "Objects")))
            {
                if (Resolve(s_Ref, p_Partition) is not var (s_Object, s_ObjectPartition))
                    continue;

                WalkObject(s_Object, s_ObjectPartition, p_World, p_Context, p_Depth);
            }
        }
        finally
        {
            m_Active.Remove(p_Blueprint);
        }
    }

    private void WalkObject(DataContainerBase p_Object, DatabasePartitionBase p_Partition, Matrix4x4 p_Parent, Context p_Context, int p_Depth)
    {
        if (Ebx.IsA(p_Object, "SubWorldReferenceObjectData"))
            WalkSubWorld(p_Object, p_Partition, p_Context, p_Depth);
        else if (Ebx.IsA(p_Object, "ReferenceObjectData"))
            WalkReference(p_Object, p_Partition, p_Parent, p_Context, p_Depth);
        else if (Ebx.IsA(p_Object, "StaticModelGroupEntityData"))
            WalkStaticModelGroup(p_Object, p_Partition, p_Parent, p_Context);
        else
            Skip($"{p_Object.GetType().Name} (not a placement)");
    }

    private void WalkReference(DataContainerBase p_Reference, DatabasePartitionBase p_Partition, Matrix4x4 p_Parent, Context p_Context, int p_Depth)
    {
        if (Ebx.Field(p_Reference, "Excluded") is true)
        {
            Skip("excluded reference objects");
            return;
        }

        if (Ebx.Field(p_Reference, "Blueprint") is not CtrRefBase s_BlueprintRef || Resolve(s_BlueprintRef, p_Partition) is not var (s_Blueprint, s_BlueprintPartition))
            return;

        var s_Local = Ebx.Transform(Ebx.Field(p_Reference, "BlueprintTransform")) ?? Matrix4x4.Identity;
        var s_World = s_Local * p_Parent;
        var s_Name = Ebx.Name(s_Blueprint);
        var s_Source = new FieldPlacementSource(p_Partition.Name, p_Reference.InstanceId, "BlueprintTransform");

        if (Ebx.IsA(s_Blueprint, "ObjectBlueprint"))
        {
            var s_Mesh = MeshOf(s_Blueprint, s_BlueprintPartition);
            if (s_Mesh is null)
            {
                Skip($"{ObjectTypeOf(s_Blueprint, s_BlueprintPartition)} (object blueprints without a mesh)");
                return;
            }

            Add(s_Mesh, s_World, p_Parent, s_Source, p_Context.Enter(s_Name).Through(new PlacementLink(s_Source, s_Local)));
            return;
        }

        var s_Context = Ebx.IsA(p_Reference, "WorldPartReferenceObjectData")
            ? p_Context.IntoWorldPart(s_Name, s_World)
            : p_Context.Enter(s_Name).Through(new PlacementLink(s_Source, s_Local));
        WalkBlueprint(s_Blueprint, s_BlueprintPartition, s_World, s_Context, p_Depth + 1);
    }

    private void WalkSubWorld(DataContainerBase p_Reference, DatabasePartitionBase p_Partition, Context p_Context, int p_Depth)
    {
        var s_Bundle = Ebx.Field(p_Reference, "BundleName") as string ?? "";
        var s_Inclusion = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);

        if (Ebx.Field(p_Reference, "InclusionSettings") is CtrRefBase s_SettingsRef && Resolve(s_SettingsRef, p_Partition) is var (s_Settings, s_SettingsPartition))
        {
            foreach (var s_SettingRef in Ebx.Refs(Ebx.Field(s_Settings, "Settings")))
            {
                if (Resolve(s_SettingRef, s_SettingsPartition) is not var (s_Setting, s_SettingPartition)
                    || Ebx.Field(s_Setting, "Criterion") is not CtrRefBase s_CriterionRef)
                    continue;

                // The criterion (e.g. GameMode) is often in a shared partition the level's bundles don't hold
                // (BF3). The enabled options are here, so filtering still works under a stand-in name.
                var s_Criterion = Resolve(s_CriterionRef, s_SettingPartition)?.Instance;
                var s_CriterionName = s_Criterion is null
                    ? $"Criterion {s_CriterionRef.PartitionGuid.ToString()[..8]} (not mounted)"
                    : Ebx.Field(s_Criterion, "Name") as string ?? "";
                if (s_CriterionName.Length == 0)
                    continue;

                var s_Enabled = Ebx.Strings(Ebx.Field(s_Setting, "EnabledOptions"));
                s_Inclusion[s_CriterionName] = s_Enabled;

                if (!m_Criteria.TryGetValue(s_CriterionName, out var s_Options))
                    m_Criteria[s_CriterionName] = s_Options = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
                if (s_Criterion is not null)
                    s_Options.UnionWith(Ebx.Strings(Ebx.Field(s_Criterion, "Options")));
                s_Options.UnionWith(s_Enabled);
            }
        }

        var s_Index = m_SubWorlds.Count;
        m_SubWorlds.Add(new LevelSubWorld(s_Index, s_Bundle, false, Ebx.Field(p_Reference, "AutoLoad") is not false, s_Inclusion, p_Context.SubWorld));

        if (s_Bundle.Length == 0)
            return;

        m_Progress?.Report($"Reading sub-world {s_Bundle}…");
        if (!m_Source.MountBundle(s_Bundle, m_Cancel))
        {
            m_Problems.Add($"Sub-world {s_Bundle}: its bundle couldn't be mounted.");
            return;
        }

        // The sub-world's SubWorldData partition is named after its bundle.
        if (m_Source.PartitionByName(s_Bundle) is not { } s_SubWorld)
        {
            m_Problems.Add($"Sub-world {s_Bundle}: no partition of that name.");
            return;
        }

        WalkBlueprint(s_SubWorld.PrimaryInstance, s_SubWorld, Matrix4x4.Identity, Context.Of(s_Index), p_Depth + 1);
    }

    private void WalkStaticModelGroup(DataContainerBase p_Group, DatabasePartitionBase p_Partition, Matrix4x4 p_Parent, Context p_Context)
    {
        IReadOnlyList<(Vector4 Rotation, Vector3 Position)>? s_Physics = null;
        var s_PhysicsIndex = 0;
        var s_PhysicsProblem = (string?)null;
        var s_Members = Ebx.Items(Ebx.Field(p_Group, "MemberDatas")).ToList();

        for (var m = 0; m < s_Members.Count; ++m)
        {
            var s_Member = s_Members[m];
            var s_Count = Convert.ToInt32(Ebx.Field(s_Member, "InstanceCount") ?? 0);
            if (s_Count == 0)
                continue;

            var s_Mesh = MeshOfEntity(Ebx.Field(s_Member, "MeshEntityType") as CtrRefBase, p_Partition)
                         ?? MeshOfEntity(Ebx.Field(s_Member, "MemberType") as CtrRefBase, p_Partition);
            var s_Transforms = Ebx.Items(Ebx.Field(s_Member, "InstanceTransforms")).ToList();
            var s_Scales = Ebx.Items(Ebx.Field(s_Member, "InstanceScale")).Select(p_S => Convert.ToSingle(p_S)).ToList();

            for (var i = 0; i < s_Count; ++i)
            {
                Matrix4x4 s_Local;
                bool s_FromPhysics;
                if (i < s_Transforms.Count && Ebx.Transform(s_Transforms[i]) is { } s_Transform)
                {
                    s_Local = s_Transform;
                    s_FromPhysics = false;
                }
                else
                {
                    // Instances without an EBX transform take the next one from the group's physics data.
                    s_Physics ??= ReadPhysics(p_Group, p_Partition, out s_PhysicsProblem) ?? [];
                    if (s_PhysicsIndex >= s_Physics.Count)
                    {
                        Skip($"static model group instances without a transform{(s_PhysicsProblem is null ? "" : $" ({s_PhysicsProblem})")}");
                        ++s_PhysicsIndex;
                        continue;
                    }

                    var (s_Rotation, s_Position) = s_Physics[s_PhysicsIndex++];
                    s_Local = Matrix4x4.CreateFromQuaternion(new Quaternion(s_Rotation.X, s_Rotation.Y, s_Rotation.Z, s_Rotation.W));
                    // To verify: whether InstanceScale applies to physics placements (EBX transforms carry their own scale).
                    if (i < s_Scales.Count && s_Scales[i] is > 0 and not 1)
                        s_Local = Matrix4x4.CreateScale(s_Scales[i]) * s_Local;
                    s_Local.Translation = s_Position;
                    s_FromPhysics = true;
                }

                if (s_Mesh is null)
                {
                    Skip("static model group members without a mesh");
                    continue;
                }

                var s_Source = new StaticModelGroupSource(p_Partition.Name, p_Group.InstanceId, m, i, s_FromPhysics);
                Add(s_Mesh, s_Local * p_Parent, p_Parent, s_Source,
                    p_Context.Enter("Static model group").Through(new PlacementLink(s_Source, s_Local, !s_FromPhysics)));
            }
        }
    }

    private IReadOnlyList<(Vector4 Rotation, Vector3 Position)>? ReadPhysics(DataContainerBase p_Group, DatabasePartitionBase p_Partition, out string? p_Problem)
    {
        p_Problem = "the group has no physics data";
        if (Ebx.Field(p_Group, "PhysicsData") is not CtrRefBase s_DataRef || Resolve(s_DataRef, p_Partition) is not var (s_Data, s_DataPartition)
            || Ebx.Field(s_Data, "Asset") is not CtrRefBase s_AssetRef || Resolve(s_AssetRef, s_DataPartition) is not var (s_Asset, _)
            || Ebx.Field(s_Asset, "Name") is not string { Length: > 0 } s_Resource)
            return null;

        var s_Transforms = m_Source.PhysicsTransforms(s_Resource, out p_Problem);
        if (s_Transforms is null)
            m_Problems.Add($"Physics placements from {s_Resource}: {p_Problem}");
        return s_Transforms;
    }

    /// <summary>The mesh of an object blueprint's entity (any entity with a <c>Mesh</c> field), lowercase; null without one.</summary>
    private string? MeshOf(DataContainerBase p_Blueprint, DatabasePartitionBase p_Partition) =>
        MeshOfEntity(Ebx.Field(p_Blueprint, "Object") as CtrRefBase, p_Partition);

    private string? MeshOfEntity(CtrRefBase? p_Entity, DatabasePartitionBase p_Partition)
    {
        if (p_Entity is null || Resolve(p_Entity, p_Partition) is not var (s_Entity, s_EntityPartition)
            || Ebx.Field(s_Entity, "Mesh") is not CtrRefBase s_MeshRef || Resolve(s_MeshRef, s_EntityPartition) is not var (s_Mesh, _))
            return null;

        return Ebx.Field(s_Mesh, "Name") is string { Length: > 0 } s_Name ? s_Name.ToLowerInvariant() : null;
    }

    private string ObjectTypeOf(DataContainerBase p_Blueprint, DatabasePartitionBase p_Partition) =>
        Ebx.Field(p_Blueprint, "Object") is CtrRefBase s_Ref && Resolve(s_Ref, p_Partition) is var (s_Object, _)
            ? s_Object.GetType().Name
            : "ObjectBlueprint";

    private void Add(string p_Mesh, Matrix4x4 p_World, Matrix4x4 p_Parent, PlacementSource p_Source, Context p_Context)
    {
        m_Placements.Add(new LevelPlacement(m_Placements.Count, p_Mesh, p_World, p_Parent, p_Source, p_Context.SubWorld, p_Context.WorldPart, p_Context.Path,
            p_Context.Links, p_Context.Root));
        if (m_Placements.Count % 1000 == 0)
            m_Progress?.Report($"{m_Placements.Count:N0} placements…");
    }

    private void Skip(string p_What) => m_Skipped[p_What] = m_Skipped.GetValueOrDefault(p_What) + 1;

    /// <summary>A reference's instance and the partition it's in; null when it's null or its partition isn't mounted.</summary>
    private (DataContainerBase Instance, DatabasePartitionBase Partition)? Resolve(CtrRefBase p_Ref, DatabasePartitionBase p_From)
    {
        if (p_Ref.IsNull())
            return null;

        var s_Partition = p_Ref.PartitionGuid == p_From.PartitionGuid ? p_From : m_Source.PartitionByGuid(p_Ref.PartitionGuid);
        if (s_Partition is null)
        {
            Skip("references into partitions that aren't mounted");
            return null;
        }

        if (!m_Instances.TryGetValue(s_Partition, out var s_ById))
        {
            s_ById = new Dictionary<DataContainerId, DataContainerBase>();
            foreach (var s_Instance in s_Partition.Instances)
                s_ById.TryAdd(s_Instance.InstanceId, s_Instance);
            m_Instances[s_Partition] = s_ById;
        }

        return s_ById.TryGetValue(p_Ref.InstanceId, out var s_Found) ? (s_Found, s_Partition) : null;
    }
}

/// <summary>Reads EBX instances by type and field name, whatever engine generated their classes.</summary>
internal static class Ebx
{
    private static readonly ConcurrentDictionary<(Type, string), PropertyInfo?> s_Fields = new();

    /// <summary>Whether the instance's type, or one it derives from, has this name.</summary>
    public static bool IsA(object p_Object, string p_TypeName)
    {
        for (var s_Type = p_Object.GetType(); s_Type is not null; s_Type = s_Type.BaseType)
        {
            if (s_Type.Name == p_TypeName)
                return true;
        }

        return false;
    }

    /// <summary>A field's value (names compare ignoring case), or null when the type has no such field.</summary>
    public static object? Field(object? p_Object, string p_Name)
    {
        if (p_Object is null)
            return null;

        var s_Property = s_Fields.GetOrAdd((p_Object.GetType(), p_Name), p_Key =>
            p_Key.Item1.GetProperty(p_Key.Item2, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase));
        return s_Property?.GetValue(p_Object);
    }

    /// <summary>An instance's <c>Name</c> field, or its type name.</summary>
    public static string Name(object p_Object) =>
        Field(p_Object, "Name") is string { Length: > 0 } s_Name ? s_Name[(s_Name.LastIndexOf('/') + 1)..] : p_Object.GetType().Name;

    public static IEnumerable<object> Items(object? p_List) =>
        p_List is IEnumerable s_List and not string ? s_List.Cast<object>() : [];

    public static IEnumerable<CtrRefBase> Refs(object? p_List) => Items(p_List).OfType<CtrRefBase>();

    public static IReadOnlyList<string> Strings(object? p_List) => Items(p_List).OfType<string>().ToList();

    /// <summary>A <c>LinearTransform</c> (right, up, forward, trans) as a matrix; null when it isn't one.</summary>
    public static Matrix4x4? Transform(object? p_Transform)
    {
        if (p_Transform is null || Vector(Field(p_Transform, "right")) is not { } s_Right || Vector(Field(p_Transform, "up")) is not { } s_Up
            || Vector(Field(p_Transform, "forward")) is not { } s_Forward || Vector(Field(p_Transform, "trans")) is not { } s_Trans)
            return null;

        return new Matrix4x4(
            s_Right.X, s_Right.Y, s_Right.Z, 0,
            s_Up.X, s_Up.Y, s_Up.Z, 0,
            s_Forward.X, s_Forward.Y, s_Forward.Z, 0,
            s_Trans.X, s_Trans.Y, s_Trans.Z, 1);
    }

    /// <summary>
    /// A copy of a <c>LinearTransform</c> (as an example of the engine's type) holding <paramref name="p_Matrix"/>:
    /// rows right, up, forward, trans.
    /// </summary>
    public static object WithTransform(object? p_Template, Matrix4x4 p_Matrix)
    {
        if (p_Template is null || Transform(p_Template) is null)
            throw new InvalidOperationException("The field isn't a LinearTransform.");

        var s_Copy = Edits.ValueCloner.Clone(p_Template)!;
        SetVector(Field(s_Copy, "right")!, new Vector3(p_Matrix.M11, p_Matrix.M12, p_Matrix.M13));
        SetVector(Field(s_Copy, "up")!, new Vector3(p_Matrix.M21, p_Matrix.M22, p_Matrix.M23));
        SetVector(Field(s_Copy, "forward")!, new Vector3(p_Matrix.M31, p_Matrix.M32, p_Matrix.M33));
        SetVector(Field(s_Copy, "trans")!, p_Matrix.Translation);
        return s_Copy;
    }

    private static void SetVector(object p_Vector, Vector3 p_Value)
    {
        Set(p_Vector, "x", p_Value.X);
        Set(p_Vector, "y", p_Value.Y);
        Set(p_Vector, "z", p_Value.Z);
    }

    private static void Set(object p_Object, string p_Name, object p_Value) =>
        p_Object.GetType().GetProperty(p_Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)!.SetValue(p_Object, p_Value);

    private static Vector3? Vector(object? p_Vector) =>
        p_Vector is not null && Field(p_Vector, "x") is float s_X && Field(p_Vector, "y") is float s_Y && Field(p_Vector, "z") is float s_Z
            ? new Vector3(s_X, s_Y, s_Z)
            : null;
}
