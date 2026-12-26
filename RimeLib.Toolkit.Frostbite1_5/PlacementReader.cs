using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Havok.Frostbite1_5;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// Every model of a level with its places: the references of the level to blueprints, and the members of its model groups, which
/// the game gathered from references and whose places are with the group's physics.
/// </summary>
public sealed class PlacementReader(GameContent p_Content, ModelReader p_Models)
{
    private const string c_Middlegrowth = "MiddlegrowthModelGroupEntityData";
    private static readonly string[] s_Groups = ["StaticModelGroupEntityData", "RigidModelGroupEntityData", c_Middlegrowth, "ForestEntityData"];

    private readonly Dictionary<(string Blueprint, string? ShaderSet), int> m_Known = [];
    private readonly Dictionary<string, int> m_Skipped = [];

    public List<ImportedModel> Models { get; } = [];
    public List<ImportedPlacement> Placements { get; } = [];

    /// <summary>Why how many objects of the level have no placement.</summary>
    public IReadOnlyDictionary<string, int> Skipped => m_Skipped;

    /// <param name="p_Replaced">The objects that the mode has its own of.</param>
    public void Read(DbxInstance p_Level, IReadOnlySet<string> p_Replaced)
    {
        foreach (var s_Object in p_Content.FollowAll(p_Level, "Objects"))
        {
            if (p_Replaced.Contains(s_Object.Id))
                Skip("a crate of a rush, where the mode puts a station");
            else if (s_Object.Type == "ReferenceObjectData")
                AddReference(s_Object);
            else if (s_Groups.Contains(s_Object.Type))
                AddGroup(s_Object);
        }
    }

    private void Skip(string p_Reason) => m_Skipped[p_Reason] = m_Skipped.GetValueOrDefault(p_Reason) + 1;

    private void AddReference(DbxInstance p_Reference)
    {
        if (p_Reference.Reference("ReferencedObject") == null)
            Skip("a reference to nothing");
        else if (p_Content.Follow(p_Reference, "ReferencedObject") is not { } s_Blueprint)
            Skip("a blueprint that is not in the game");
        else
            Add(s_Blueprint, p_Content.Follow(s_Blueprint, "Object"), null, p_Content.Follow(p_Reference, "MeshShaderSet"), p_Reference.Transform(), p_Reference.Id, null);
    }

    private void AddGroup(DbxInstance p_Group)
    {
        // The objects of a group are numbered through its members, in the order of the places.
        var s_Asset = p_Content.Follow(p_Content.Follow(p_Group, "PhysicsData"), "Asset");
        var s_Places = p_Content.Partition(s_Asset?.Text("Name") ?? "")?.Instances.FirstOrDefault(p_I => p_I.Field("Transforms") != null);
        var s_Values = s_Places?.Field("Transforms")!.Floats() ?? [];
        var s_Numbers = s_Places?.Field("Enums")?.Integers() ?? [];
        if (s_Values.Length != 16 * s_Numbers.Length)
            throw new InvalidDataException($"The group {p_Group.Text("Name")} has {s_Values.Length / 16} places for {s_Numbers.Length} objects.");

        // Soldiers walk through the middlegrowth, though its bushes have bodies.
        var s_Physics = p_Group.Type != c_Middlegrowth && p_Content.Resource(s_Asset?.Text("Name") ?? "") is (var s_Data, ResourceType.HavokPhysicsData) ? new PhysicsFile(s_Data) : null;
        // A member with a single shape can have the plain name.
        var s_Bodies = s_Physics?.Bodies.Where(p_Body => p_Body.Name is PhysicsFile.Detail or PhysicsFile.Hull).ToList();
        var s_Members = p_Content.FollowAll(p_Group, "MemberDatas").ToList();
        if (s_Bodies != null && s_Bodies.Count != s_Members.Count)
            throw new InvalidDataException($"The group {p_Group.Text("Name")} has {s_Bodies.Count} bodies for {s_Members.Count} members.");

        var s_Next = 0;
        foreach (var (s_Index, s_Member) in s_Members.Index())
        {
            var s_Body = s_Physics == null ? null : new GroupBody(s_Physics, s_Bodies![s_Index], Number(s_Member, "FirstPhysicsPart"), Number(s_Member, "PhysicsPartCountPerInstance"));
            var s_Blueprint = p_Content.Follow(s_Member, "MemberType");
            var s_Mesh = p_Content.Follow(s_Member, "MeshEntityType");
            foreach (var s_Spawn in s_Member.Items("SpawnDatas").Select(DbxInstance.Named))
            {
                var s_Number = s_Spawn["Enumeration"].Integers()[0];
                if (s_Next >= s_Numbers.Length || s_Numbers[s_Next] != s_Number)
                    throw new InvalidDataException($"The objects of the group {p_Group.Text("Name")} are in another order than its places.");

                var s_Transform = new Matrix4x4(
                    s_Values[16 * s_Next], s_Values[16 * s_Next + 1], s_Values[16 * s_Next + 2], 0,
                    s_Values[16 * s_Next + 4], s_Values[16 * s_Next + 5], s_Values[16 * s_Next + 6], 0,
                    s_Values[16 * s_Next + 8], s_Values[16 * s_Next + 9], s_Values[16 * s_Next + 10], 0,
                    s_Values[16 * s_Next + 12], s_Values[16 * s_Next + 13], s_Values[16 * s_Next + 14], 1);
                s_Next++;
                Add(s_Blueprint, p_Content.Follow(s_Blueprint, "Object"), s_Mesh, p_Content.Follow(s_Member.Partition, s_Spawn.GetValueOrDefault("MeshShaderSet")?.Reference),
                    s_Transform, $"{p_Group.Id}/{s_Number}", s_Body);
            }
        }

        if (s_Next != s_Numbers.Length)
            throw new InvalidDataException($"The members of the group {p_Group.Text("Name")} have {s_Next} of its {s_Numbers.Length} objects.");
    }

    private static int Number(DbxInstance p_Instance, string p_Field) => p_Instance.Field(p_Field)?.Integers() is [var s_Number, ..] ? s_Number : 0;

    /// <param name="p_MeshEntity">The entity with the mesh, when that is not the blueprint's object.</param>
    private void Add(DbxInstance? p_Blueprint, DbxInstance? p_Entity, DbxInstance? p_MeshEntity, DbxInstance? p_ShaderSet, Matrix4x4 p_Transform, string p_Id, GroupBody? p_Group)
    {
        var s_Mesh = (p_MeshEntity ?? p_Entity)?.Reference("Mesh");
        if (s_Mesh == null || DbxPartition.Split(s_Mesh).Partition is not { } s_MeshName)
        {
            // AmbienceReader reads the effects.
            if (p_Entity?.Type != "EffectEntityData")
                Skip($"a {p_Entity?.Type ?? p_Blueprint?.Type ?? "blueprint"} without a mesh");
            return;
        }

        var s_ShaderSet = (p_ShaderSet ?? p_Content.Follow(p_Entity, "MeshShaderSet"))?.Id;
        var s_Name = p_Blueprint == null ? s_MeshName : $"{p_Blueprint.Partition.Name}{(p_Blueprint.Id == p_Blueprint.Partition.PrimaryId.ToLowerInvariant() ? "" : "/" + p_Blueprint.Text("Name").Split('/')[^1])}";
        var s_Key = (s_Name.ToLowerInvariant(), s_ShaderSet);
        if (!m_Known.TryGetValue(s_Key, out var s_Model))
        {
            s_Model = -1;
            var s_Variant = m_Known.Keys.Count(p_K => p_K.Blueprint == s_Key.Item1);
            if (p_Models.Read(s_Variant == 0 ? s_Key.Item1 : $"{s_Key.Item1}_v{s_Variant}", p_Blueprint, s_MeshName, s_ShaderSet, p_Content.Follow(p_Entity, "PhysicsData"), p_Group) is { } s_Read)
            {
                s_Model = Models.Count;
                Models.Add(s_Read);
            }

            m_Known[s_Key] = s_Model;
        }

        if (s_Model < 0)
            Skip($"the mesh {s_MeshName} has nothing to show");
        else
            Placements.Add(new ImportedPlacement(p_Id, s_Model, p_Transform));
    }
}
