using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

public class DerivedFields : IDerivedFields
{
    private const string c_RuntimeComponentCount = "GameEntityData.RuntimeComponentCount";
    private const string c_IndexInBlueprint = "GameObjectData.IndexInBlueprint";
    private const string c_TemplateName = "EmitterTemplateData.Name";
    private const string c_NameHash = "SoundDataAsset.NameHash";
    private const string c_MeshNameHash = "MeshAsset.NameHash";
    private const string c_ScaleIndex = "GroupHavokAsset.ExternalAssetScaleIndex";
    private const string c_ScaledAssets = "PhysicsEntityData.ScaledAssets";
    private const string c_ConstrainedObject = "PhysicsConstraintData.ConstrainedObject";
    private const string c_MeshEntityType = "StaticModelGroupMemberData.MeshEntityType";
    private const string c_Normals = "VectorShapeData.Normals";
    private const ushort c_NoIndex = ushort.MaxValue;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IReadOnlySet<string> Fields { get; } = new HashSet<string> { c_RuntimeComponentCount, c_IndexInBlueprint, c_TemplateName, c_NameHash, c_MeshNameHash, c_ScaleIndex, c_ScaledAssets, c_ConstrainedObject, c_MeshEntityType, c_Normals };

    public void Derive(DatabasePartitionBase p_Partition, ConversionReport p_Report)
    {
        var s_Partition = Scope.Of(p_Partition);
        ListLinkedObjects(p_Partition);
        NumberObjects(p_Partition, s_Partition, 0);
        Name(p_Partition);

        // The game reads every mesh variation entry's mesh and each of its materials, so an entry
        // missing one the closure left out goes.
        bool Missing(ICtrRef<IMeshVariationDatabaseEntry> p_Entry) =>
            s_Partition.Find(p_Entry) is IMeshVariationDatabaseEntry s_Entry
            && (s_Entry.Mesh.IsNull() || s_Entry.Materials.Any(p_M => p_M.Material.IsNull()));

        // A redirect takes the materials of its mesh's plain entry in the same database, which the
        // game reads without checking it is there.
        foreach (var s_Database in s_Partition.Instances.Values.OfType<IMeshVariationDatabase>())
        {
            var s_Entries = MeshVariationRules.References(s_Database.Entries);
            var s_Redirects = MeshVariationRules.References(s_Database.RedirectEntries);
            s_Entries.RemoveAll(Missing);
            var s_Plain = s_Entries.Select(p_E => s_Partition.Find(p_E)).OfType<IMeshVariationDatabaseEntry>()
                .Where(p_E => p_E.VariationAssetNameHash == 0).Select(p_E => (p_E.Mesh.PartitionGuid, p_E.Mesh.InstanceId)).ToHashSet();
            s_Redirects.RemoveAll(p_R => Missing(p_R)
                || s_Partition.Find(p_R) is IMeshVariationDatabaseEntry s_Redirect && !s_Plain.Contains((s_Redirect.Mesh.PartitionGuid, s_Redirect.Mesh.InstanceId)));
        }

        // An object's physics keeps its assets by scale, the unscaled one first; only a static model
        // group's own physics refers to its group asset directly.
        var s_GroupPhysics = s_Partition.Instances.Values.OfType<IStaticModelGroupEntityData>()
            .Select(p_G => s_Partition.Find(p_G.PhysicsData)).ToHashSet();
        foreach (var s_Physics in s_Partition.Instances.Values.OfType<IPhysicsEntityData>())
        {
            if (s_GroupPhysics.Contains((DataContainerBase)s_Physics) || s_Physics.ScaledAssets.Count > 0 || s_Physics.Asset.IsNull())
                continue;

            s_Physics.ScaledAssets.Add(new SharedRef<IHavokAsset>(s_Physics.Asset.PartitionGuid, s_Physics.Asset.InstanceId));
            s_Physics.Asset = new SharedRef<IHavokAsset>();
        }

        // A constraint names the object it constrains; where it has none, a link from it to an object
        // says which, and is the constraint's field rather than a connection.
        foreach (var s_Bus in s_Partition.Instances.Values.OfType<IDataBusData>())
        {
            var s_Named = s_Bus.LinkConnections.Where(p_Link =>
                s_Partition.Find(p_Link.Source) is IPhysicsConstraintData { ConstrainedObject: var s_Object } && s_Object.IsNull()
                && s_Partition.Find(p_Link.Target) is IReferenceObjectData).ToList();
            foreach (var s_Link in s_Named)
            {
                ((IPhysicsConstraintData)s_Partition.Find(s_Link.Source)!).ConstrainedObject =
                    new SharedRef<IReferenceObjectData>(s_Link.Target.PartitionGuid, s_Link.Target.InstanceId);
                s_Bus.LinkConnections.Remove(s_Link);
            }
        }

        // A shape has a normal per point, up for the flat areas a level's shapes are.
        foreach (var s_Shape in s_Partition.Instances.Values.OfType<IVectorShapeData>().Where(p_S => p_S.Normals.Count != p_S.Points.Count))
            s_Shape.Normals = s_Shape.Points.Select(_ => (IVec3)new Vec3 { y = 1 }).ToList();

        // One scale index per external asset, the unscaled one where the source gives none.
        foreach (var s_Group in s_Partition.Instances.Values.OfType<IGroupHavokAsset>())
            while (s_Group.ExternalAssetScaleIndex.Count < s_Group.ExternalAssets.Count)
                s_Group.ExternalAssetScaleIndex.Add(0);

        foreach (var s_Entity in s_Partition.Instances.Values.OfType<IGameEntityData>())
        {
            // A component in another partition would have to be counted with its own; the value converted is kept.
            if (ComponentCount(s_Entity.Components, s_Partition) is not { } s_Count)
                ConversionReport.Count(p_Report.Underived, $"{c_RuntimeComponentCount}: a component in another partition");
            else if (s_Count > sbyte.MaxValue)
                ConversionReport.Count(p_Report.Underived, $"{c_RuntimeComponentCount}: more than {sbyte.MaxValue} components");
            else
                s_Entity.RuntimeComponentCount = (sbyte)s_Count;
        }
    }

    /// <summary>
    /// Numbers the objects of each level's or sub-world's layers after its own, layer by layer in the
    /// order it references them.
    /// </summary>
    public void DeriveAcross(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier, ConversionReport p_Report)
    {
        MemberMeshes(p_Partitions, p_Earlier, p_Report);

        var s_Partitions = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        var s_Numbered = new HashSet<GUID>();
        foreach (var s_World in p_Partitions.Where(p_P => p_P.PrimaryInstance is ISubWorldData))
        {
            var s_Next = s_World.Instances.OfType<IGameObjectData>().Count(p_O => p_O.IndexInBlueprint != c_NoIndex);
            foreach (var s_Layer in s_World.Instances.OfType<IWorldPartReferenceObjectData>().OrderBy(p_R => p_R.IndexInBlueprint))
            {
                if (!s_Partitions.TryGetValue(s_Layer.Blueprint.PartitionGuid, out var s_Part) || s_Part.PrimaryInstance is not IWorldPartData)
                    continue;

                s_Next += NumberObjects(s_Part, Scope.Of(s_Part), s_Next);
                s_Numbered.Add(s_Part.PartitionGuid);
            }
        }

        foreach (var s_Part in p_Partitions.Where(p_P => p_P.PrimaryInstance is IWorldPartData && !s_Numbered.Contains(p_P.PartitionGuid)))
            ConversionReport.Count(p_Report.Underived, $"{c_IndexInBlueprint}: a world part no level converted with it references, numbered from 0");
    }

    /// <summary>
    /// Gives each static model group member the mesh entity it is drawn with, in the group's own
    /// partition: composite or rigid after the mesh of the member's type, which is all an engine that
    /// draws the member type itself sets.
    /// </summary>
    private static void MemberMeshes(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier, ConversionReport p_Report)
    {
        var s_Converted = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        var s_Scopes = new Dictionary<GUID, Scope?>();
        DataContainerBase? Find(ICtrRef<object> p_Ref)
        {
            if (!s_Scopes.TryGetValue(p_Ref.PartitionGuid, out var s_Scope))
                s_Scopes[p_Ref.PartitionGuid] = s_Scope = (s_Converted.GetValueOrDefault(p_Ref.PartitionGuid) ?? p_Earlier(p_Ref.PartitionGuid)) is { } s_Partition ? Scope.Of(s_Partition) : null;
            return s_Scope?.Find(p_Ref);
        }

        foreach (var s_Partition in p_Partitions.OfType<DatabasePartition>())
        {
            foreach (var s_Group in s_Partition.InstanceMap.Values.OfType<IStaticModelGroupEntityData>().ToList())
            {
                for (var i = 0; i < s_Group.MemberDatas.Count; ++i)
                {
                    var s_Member = s_Group.MemberDatas[i];
                    if (!s_Member.MeshEntityType.IsNull())
                        continue;

                    if (Find(s_Member.MemberType) is not IStaticModelEntityData { Mesh: var s_Mesh } || s_Mesh.IsNull())
                    {
                        ConversionReport.Count(p_Report.Underived, $"{c_MeshEntityType}: a member whose type's mesh is not converted with it");
                        continue;
                    }

                    ISpatialEntityData s_Entity;
                    if (Find(s_Mesh) is ICompositeMeshAsset)
                    {
                        var s_Composite = GameTypes.Of(s_Group).Create<ICompositeMeshEntityData>();
                        s_Composite.Mesh = new SharedRef<ICompositeMeshAsset>(s_Mesh.PartitionGuid, s_Mesh.InstanceId);
                        s_Entity = s_Composite;
                    }
                    else
                    {
                        var s_Rigid = GameTypes.Of(s_Group).Create<IRigidMeshEntityData>();
                        s_Rigid.Mesh = new SharedRef<IRigidMeshAsset>(s_Mesh.PartitionGuid, s_Mesh.InstanceId);
                        s_Entity = s_Rigid;
                    }

                    var s_Guid = PartitionConversion.Derived(s_Partition.PartitionGuid, $"{c_MeshEntityType}/{((DataContainerBase)s_Group).InstanceId}/{i}");
                    var s_Instance = (DataContainerBase)s_Entity;
                    s_Instance.InstanceId = new DataContainerId.Guid(s_Guid);
                    s_Entity.Transform = new LinearTransform
                    {
                        right = new Vec3 { x = 1 },
                        up = new Vec3 { y = 1 },
                        forward = new Vec3 { z = 1 },
                    };
                    s_Entity.IndexInBlueprint = c_NoIndex;
                    s_Entity.IsEventConnectionTarget = 3;
                    s_Entity.IsPropertyConnectionTarget = 3;
                    s_Partition.InstanceMap[s_Instance.InstanceId] = s_Instance;
                    s_Member.MeshEntityType = new SharedRef<IEntityData>(s_Partition.PartitionGuid, s_Instance.InstanceId);
                }
            }
        }
    }

    private sealed record Scope(GUID Partition, Dictionary<DataContainerId, DataContainerBase> Instances)
    {
        public static Scope Of(DatabasePartitionBase p_Partition) =>
            new(p_Partition.PartitionGuid, p_Partition.Instances.ToDictionary(p_I => p_I.InstanceId));

        /// <summary>The instance a reference points at in the partition, if it points into it.</summary>
        public DataContainerBase? Find(ICtrRef<object> p_Ref) =>
            p_Ref.PartitionGuid == Partition ? Instances.GetValueOrDefault(p_Ref.InstanceId) : null;
    }

    /// <summary>
    /// Names an emitter's document and template after the partition, where they have no name, and
    /// sets each sound's name hash.
    /// </summary>
    private static void Name(DatabasePartitionBase p_Partition)
    {
        var s_Unnamed = GameTypes.Of(p_Partition.PrimaryInstance).Create<IEmitterTemplateData>().Name;

        foreach (var s_Instance in p_Partition.Instances)
        {
            switch (s_Instance)
            {
                case IEmitterDocument { Name.Length: 0 } s_Document:
                    s_Document.Name = p_Partition.Name;
                    break;
                case IEmitterTemplateData s_Template when s_Template.Name.Length == 0 || s_Template.Name == s_Unnamed:
                    s_Template.Name = p_Partition.Name;
                    break;
            }
        }

        foreach (var s_Sound in p_Partition.Instances.OfType<ISoundDataAsset>())
            s_Sound.NameHash = Frostbite.Utils.HashQuick(s_Sound.Name);

        // A mesh asset finds its MeshSet by the hash of its name in lower case.
        foreach (var s_Mesh in p_Partition.Instances.OfType<IMeshAsset>())
            s_Mesh.NameHash = Frostbite.Utils.HashQuickLowerCase(s_Mesh.Name);
    }

    /// <summary>
    /// Lists in a world part the objects nothing in it refers to, which other blueprints link to (a
    /// mode's spawn points and areas): the game creates only listed objects.
    /// </summary>
    private static void ListLinkedObjects(DatabasePartitionBase p_Partition)
    {
        if (p_Partition.PrimaryInstance is not IWorldPartData s_Part)
            return;

        var s_Referenced = p_Partition.Instances.Where(p_I => !ReferenceEquals(p_I, s_Part))
            .SelectMany(PartitionConversion.References)
            .Concat(s_Part.Objects.Cast<CtrRefBase>())
            .Where(p_R => p_R.PartitionGuid == p_Partition.PartitionGuid)
            .Select(p_R => p_R.InstanceId)
            .ToHashSet();
        foreach (var s_Object in p_Partition.Instances.OfType<IGameObjectData>().Where(p_O => !s_Referenced.Contains(((DataContainerBase)p_O).InstanceId)))
            s_Part.Objects.Add(new SharedRef<IGameObjectData>(p_Partition.PartitionGuid, ((DataContainerBase)s_Object).InstanceId));
    }

    /// <summary>
    /// Numbers a blueprint's objects and their components from <paramref name="p_First"/> in the
    /// order a walk through them first reaches them, returning how many; components of components,
    /// an effect's objects and objects the walk does not reach have no index.
    /// </summary>
    private static int NumberObjects(DatabasePartitionBase p_Partition, Scope p_Scope, int p_First)
    {
        foreach (var s_Object in p_Scope.Instances.Values.OfType<IGameObjectData>())
            s_Object.IndexInBlueprint = c_NoIndex;

        IEnumerable<ICtrRef<object>> s_Roots = p_Partition.PrimaryInstance switch
        {
            IPrefabBlueprint s_Prefab => s_Prefab.Objects,
            IObjectBlueprint s_Blueprint => [s_Blueprint.Object],
            _ => [],
        };

        var s_Next = p_First;
        var s_Reached = new HashSet<IGameObjectData>(ReferenceEqualityComparer.Instance);
        foreach (var s_Root in s_Roots)
            Number(s_Root, null, 0);
        return s_Next - p_First;

        void Number(ICtrRef<object> p_Ref, IGameObjectData? p_Parent, int p_Depth)
        {
            if (p_Scope.Find(p_Ref) is not IGameObjectData s_Object || !s_Reached.Add(s_Object))
                return;

            if (p_Depth == 0 || (p_Depth == 1 && p_Parent is not IEffectEntityData))
                s_Object.IndexInBlueprint = (ushort)s_Next++;

            foreach (var s_Component in Components(s_Object))
                Number(s_Component, s_Object, p_Depth + 1);
        }
    }

    private static IEnumerable<ICtrRef<object>> Components(IGameObjectData p_Object) => p_Object switch
    {
        IGameEntityData s_Entity => s_Entity.Components,
        IEffectEntityData s_Effect => s_Effect.Components,
        IComponentData s_Component => s_Component.Components,
        _ => [],
    };

    /// <summary>
    /// The components among these objects and, through each, its own (an entity's components are
    /// its own), or none if one is in another partition. A null reference counts as a component,
    /// as one the build left out.
    /// </summary>
    private static int? ComponentCount(IEnumerable<ICtrRef<object>> p_Objects, Scope p_Scope)
    {
        var s_Count = 0;
        foreach (var s_Ref in p_Objects)
        {
            if (s_Ref.IsNull())
            {
                s_Count++;
                continue;
            }

            switch (p_Scope.Find(s_Ref))
            {
                case null:
                    return null;
                case IComponentData s_Component:
                    if (ComponentCount(s_Component.Components, p_Scope) is not { } s_Own)
                        return null;
                    s_Count += 1 + s_Own;
                    break;
            }
        }

        return s_Count;
    }
}
