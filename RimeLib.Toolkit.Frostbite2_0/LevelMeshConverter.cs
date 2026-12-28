using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Havok;
using RimeLib.Math;
using RimeLib.Mesh;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using SharpGLTF.Scenes;
using SharpGLTF.Transforms;

namespace RimeLib.Toolkit.Frostbite2_0;

public class LevelMeshConverter
{
    private readonly Dictionary<string, List<ILinearTransform>> m_MeshLocations = new();
    private readonly List<KeyValuePair<LightBuilder, ILinearTransform>> m_Lights = [];
    private IEngineMounter m_Mounter;
    private TextWriter m_Writer;

    public LevelMeshConverter(IEngineMounter p_Mounter, TextWriter p_Writer)
    {
        m_Mounter = p_Mounter;
        m_Writer = p_Writer;
    }

    private void HandleVehicleBlueprint(IVehicleBlueprint p_Blueprint, ILinearTransform p_Transform)
    {
        m_Writer.WriteLine($"{p_Blueprint.Name} located at ({p_Transform.trans})");
    }

    private void HandleSoldierBlueprint(ISoldierBlueprint p_Blueprint, ILinearTransform p_Transform)
    {
        m_Writer.WriteLine($"{p_Blueprint.Name} located at ({p_Transform.trans})");
    }

    private void HandleSpatialPrefabBlueprint(ISpatialPrefabBlueprint p_Blueprint, ILinearTransform p_TransformBase, Dictionary<int, bool>? p_Fields = null)
    {
        m_Writer.WriteLine($"{p_Blueprint.Name} located at ({p_TransformBase.trans})");

        HandlePrefabBlueprint(p_Blueprint, p_TransformBase, p_Fields);
    }

    private static ILinearTransform ToLinearTransform(Vector4 p_Rotation, Vector3 p_Translation)
    {
        var s_Matrix = Matrix4x4.CreateFromQuaternion(new Quaternion(p_Rotation.X, p_Rotation.Y, p_Rotation.Z, p_Rotation.W));
        return new LinearTransform
        {
            right = new Vec3 { x = s_Matrix.M11, y = s_Matrix.M12, z = s_Matrix.M13 },
            up = new Vec3 { x = s_Matrix.M21, y = s_Matrix.M22, z = s_Matrix.M23 },
            forward = new Vec3 { x = s_Matrix.M31, y = s_Matrix.M32, z = s_Matrix.M33 },
            trans = new Vec3 { x = p_Translation.X, y = p_Translation.Y, z = p_Translation.Z }
        };
    }

    private static ILinearTransform LinearTransform_Mul(ILinearTransform a, ILinearTransform b)
    {
        return new LinearTransform
        {
            right =
            {
                x = a.right.x * b.right.x + a.up.x * b.right.y + a.forward.x * b.right.z,
                y = a.right.y * b.right.x + a.up.y * b.right.y + a.forward.y * b.right.z,
                z = a.right.z * b.right.x + a.up.z * b.right.y + a.forward.z * b.right.z
            },
            up =
            {
                x = a.right.x * b.up.x + a.up.x * b.up.y + a.forward.x * b.up.z,
                y = a.right.y * b.up.x + a.up.y * b.up.y + a.forward.y * b.up.z,
                z = a.right.z * b.up.x + a.up.z * b.up.y + a.forward.z * b.up.z
            },
            forward =
            {
                x = a.right.x * b.forward.x + a.up.x * b.forward.y + a.forward.x * b.forward.z,
                y = a.right.y * b.forward.x + a.up.y * b.forward.y + a.forward.y * b.forward.z,
                z = a.right.z * b.forward.x + a.up.z * b.forward.y + a.forward.z * b.forward.z
            },
            trans =
            {
                // Combine translations
                x = a.right.x * b.trans.x + a.up.x * b.trans.y + a.forward.x * b.trans.z + a.trans.x,
                y = a.right.y * b.trans.x + a.up.y * b.trans.y + a.forward.y * b.trans.z + a.trans.y,
                z = a.right.z * b.trans.x + a.up.z * b.trans.y + a.forward.z * b.trans.z + a.trans.z
            }
        };
    }

    /// <summary>
    /// The objects that a prefab shows only after an event, for example the ruin and the falling model that wait inside an
    /// intact building.
    /// </summary>
    private static HashSet<object> FindHiddenObjects(IPrefabBlueprint p_Blueprint)
    {
        var s_Visible = (int)Frostbite.Utils.HashQuick("Visible");
        var s_StreamIn = (int)Frostbite.Utils.HashQuick("StreamIn");

        var s_Invisible = p_Blueprint.PropertyConnections
            .Where(p_Connection => p_Connection.TargetFieldId == s_Visible && p_Connection.Source.Get() is IBoolEntityData { DefaultValue: false })
            .Select(p_Connection => p_Connection.Target.Get());
        var s_Later = p_Blueprint.EventConnections
            .Where(p_Connection => p_Connection.TargetEvent.Id == s_StreamIn)
            .Select(p_Connection => p_Connection.Target.Get());

        return s_Invisible.Concat(s_Later).OfType<object>().ToHashSet();
    }

    private static readonly int s_Excluded = (int)Frostbite.Utils.HashQuick("Excluded");

    private static bool IsExcluded(IReferenceObjectData p_Reference, Dictionary<int, bool>? p_Fields) =>
        p_Fields?.TryGetValue(s_Excluded, out var s_Value) == true ? s_Value : p_Reference.Excluded;

    /// <summary>The fields of objects that the level or a sub-world sets, for example a door that a prefab leaves out at one place.</summary>
    private readonly Dictionary<object, Dictionary<int, bool>> m_Fields = new(ReferenceEqualityComparer.Instance);

    /// <summary>The fixed values that the connections of a blueprint give to the fields of its objects.</summary>
    /// <param name="p_Given">The fields of the blueprint itself at this place.</param>
    private static IEnumerable<(object Target, int Field, bool Value)> FindFields(IDataBusData p_Blueprint, Dictionary<int, bool>? p_Given)
    {
        foreach (var s_Connection in p_Blueprint.PropertyConnections)
        {
            var s_Value = s_Connection.Source.Get() switch
            {
                IInterfaceDescriptorData s_Interface => p_Given?.TryGetValue(s_Connection.SourceFieldId, out var s_Given) == true ? s_Given
                    : s_Interface.Fields.FirstOrDefault(p_Field => p_Field.Id == s_Connection.SourceFieldId)?.Value switch
                    {
                        "Boolean True" => true,
                        "Boolean False" => false,
                        _ => null,
                    },
                IBoolEntityData s_Bool => s_Bool.DefaultValue,
                _ => (bool?)null,
            };

            if (s_Value is { } s_Known && s_Connection.Target.Get() is { } s_Target)
                yield return (s_Target, s_Connection.TargetFieldId, s_Known);
        }
    }

    private static void Add(Dictionary<object, Dictionary<int, bool>> p_Fields, IEnumerable<(object Target, int Field, bool Value)> p_Found)
    {
        foreach (var (s_Target, s_Field, s_Value) in p_Found)
        {
            if (!p_Fields.TryGetValue(s_Target, out var s_Values))
                p_Fields.Add(s_Target, s_Values = []);

            s_Values[s_Field] = s_Value;
        }
    }

    private void HandlePrefabBlueprint(IPrefabBlueprint p_Blueprint, ILinearTransform p_TransformBase, Dictionary<int, bool>? p_Fields = null)
    {
        m_Writer.WriteLine($"PrefabBlueprint {p_Blueprint.Name} located at ({p_TransformBase.trans})");

        var s_HiddenObjects = SkipsHidden ? FindHiddenObjects(p_Blueprint) : [];
        var s_Fields = new Dictionary<object, Dictionary<int, bool>>(ReferenceEqualityComparer.Instance);
        Add(s_Fields, FindFields(p_Blueprint, p_Fields));

        var s_Placed = new Dictionary<object, PlacedModel>(ReferenceEqualityComparer.Instance);

        foreach (var s_ObjectRef in p_Blueprint.Objects)
        {
            var s_Object = s_ObjectRef.Get();
            if (s_Object is null || s_HiddenObjects.Contains(s_Object))
                continue;

            var s_ObjectFields = s_Fields.GetValueOrDefault(s_Object);
            if (SkipsHidden && s_Object is IReferenceObjectData s_Reference && IsExcluded(s_Reference, s_ObjectFields))
            {
                LeftOut.Add((s_Reference.Blueprint.Get()?.Name ?? "", LinearTransform_Mul(p_TransformBase, s_Reference.BlueprintTransform)));
                continue;
            }

            switch (s_Object)
            {
                case IReferenceObjectData s_ReferenceObjectData:
                    var s_ObjectTransform = s_ReferenceObjectData.BlueprintTransform;
                    
                    // I have no idea if this is how this is calculated, yolo?
                    var s_NewTransform = LinearTransform_Mul(p_TransformBase, s_ObjectTransform);

                    switch (s_ReferenceObjectData.Blueprint.Get())
                    {
                        case ISpatialPrefabBlueprint s_SpatialPrefabBlueprint:
                            HandleSpatialPrefabBlueprint(s_SpatialPrefabBlueprint, s_NewTransform, s_ObjectFields);
                            break;
                        case IObjectBlueprint s_ObjectBlueprint:
                            if (HandleObjectBlueprint(s_ObjectBlueprint, s_NewTransform, s_ReferenceObjectData.ObjectVariation.Get()) is { } s_Mesh)
                                s_Placed[s_Object] = new PlacedModel(s_Mesh, s_NewTransform);
                            break;
                        default:
                            m_Writer.WriteLine($"UNHANDLED OBJECT: {s_Object.GetType().Name}");
                            break;
                    }

                    break;
                case ILocalLightEntityData s_LocalLight:
                    AddLamp(new PlacedLamp(s_LocalLight, LinearTransform_Mul(p_TransformBase, s_LocalLight.Transform), FindLoop(p_Blueprint, s_LocalLight), FindHolder(p_Blueprint, p_TransformBase, s_LocalLight)));
                    break;
                case IPredestructionEntityData s_Predestruction:
                    AddPredestruction(s_Predestruction, LinearTransform_Mul(p_TransformBase, s_Predestruction.Transform));
                    break;
                case IRandomEventEntityData:
                case IObjectVariationSwitchEntityData:
                case IAreaProximityEntityData:
                case ISyncedBoolEntityData:
                case IDelayEntityData:
                case ICameraEntityData:
                case IMixerEntityData:
                case IIrReverbEntityData:
                case ISoundAreaEntityData:
                case IMathOpEntityData:
                case IFloatEntityData:
                case IVolumeVectorShapeData:
                case IBoolEntityData:
                case IOBBData:
                case ISequenceEntityData:
                case IGeometryTriggerEntityData:
                case ILocatorEntityData:
                case ISoundEntityData:
                case IRandomDelayEntityData:
                case IModelAnimationEntityData:
                    break;
                default:
                    m_Writer.WriteLine($"UNKNOWN HANDLED OBJECT {s_Object.GetType().Name}.");
                    break;
            }
        }

        foreach (var s_Connection in p_Blueprint.EventConnections.Where(p_Connection => p_Connection.SourceEvent.Id == s_OnDestroyed && p_Connection.TargetEvent.Id == s_Destroy))
        {
            if (s_Connection.Source.Get() is { } s_Source && s_Connection.Target.Get() is { } s_Target && s_Placed.TryGetValue(s_Source, out var s_SourceModel) && s_Placed.TryGetValue(s_Target, out var s_TargetModel))
                BrokenWith.Add((s_SourceModel, s_TargetModel));
        }

        foreach (var s_Target in p_Blueprint.EventConnections.Where(p_Connection => p_Connection.TargetEvent.Id == s_Collapse).Select(p_Connection => p_Connection.Target.Get()).OfType<object>().Distinct())
        {
            if (s_Placed.TryGetValue(s_Target, out var s_Falling))
                Falls.Add((s_Falling, [.. s_Placed.Values]));
        }
    }

    private static readonly int s_Intensity = (int)Frostbite.Utils.HashQuick("Intensity");

    /// <summary>What a looping sequence does with the intensity of a lamp all the time.</summary>
    /// <param name="Mean">Over time.</param>
    /// <param name="GoesOff">If it is nearly dark at some time.</param>
    internal readonly record struct LampLoop(float Mean, bool GoesOff);

    /// <summary>The loop of a lamp, or null if there is none.</summary>
    private static LampLoop? FindLoop(IPrefabBlueprint p_Blueprint, ILocalLightEntityData p_Lamp)
    {
        foreach (var s_Connection in p_Blueprint.PropertyConnections)
        {
            if (s_Connection.TargetFieldId != s_Intensity || !ReferenceEquals(s_Connection.Target.Get(), p_Lamp))
                continue;
            if (s_Connection.Source.Get() is not ISequenceEntityData { Looping: true, SequenceLength: > 0 } s_Sequence)
                continue;

            var s_Track = s_Sequence.PropertyTracks
                .Select(p_Track => p_Track.Get())
                .OfType<IFloatPropertyTrackData>()
                .FirstOrDefault(p_Track => p_Track.Id == s_Connection.SourceFieldId && p_Track.Values.Count > 0);
            if (s_Track is null)
                continue;

            var s_Holds = s_Track.InterpolationType == InterpolationType.InterpolationType_None;
            var s_Sum = s_Track.Values[0] * s_Track.Times[0];

            for (var i = 0; i < s_Track.Values.Count; ++i)
            {
                var s_IsLast = i == s_Track.Values.Count - 1;
                var s_End = s_IsLast ? s_Sequence.SequenceLength : s_Track.Times[i + 1];
                var s_Next = s_IsLast || s_Holds ? s_Track.Values[i] : s_Track.Values[i + 1];
                s_Sum += (s_Track.Values[i] + s_Next) / 2 * (s_End - s_Track.Times[i]);
            }

            const float c_DarkShare = 0.1f;
            return new LampLoop(s_Sum / s_Sequence.SequenceLength, s_Track.Values.Min() < s_Track.Values.Max() * c_DarkShare);
        }

        return null;
    }

    private static readonly int s_OnDestroyed = (int)Frostbite.Utils.HashQuick("OnDestroyed");
    private static readonly int s_Destroy = (int)Frostbite.Utils.HashQuick("Destroy");
    private static readonly int s_Collapse = (int)Frostbite.Utils.HashQuick("Collapse");

    /// <summary>The objects that the data leaves out.</summary>
    internal List<(string Name, ILinearTransform Transform)> LeftOut { get; } = [];

    /// <summary>The spheres in which the server breaks everything that can break when the level starts.</summary>
    internal List<(Vector3 Center, float Radius)> Predestructions { get; } = [];

    /// <summary>A part that can break: the model part of the intact state and of the broken one, or null if nothing is left.</summary>
    /// <param name="Damaged">The model part after the first damage, or null if nothing is left then.</param>
    /// <param name="IsFragile">It breaks with a part that it is connected to.</param>
    /// <param name="BreaksNearby">It breaks the static objects around it.</param>
    /// <param name="IsStatic">A part of a static object, which breaks with a part near it.</param>
    /// <param name="Place">The place of the part in the object. The box of its physics starts there.</param>
    internal sealed record BreakablePart(int Intact, int? Damaged, int? Broken, bool IsFragile, bool BreaksNearby, bool IsStatic, ILinearTransform Place);

    /// <summary>A part of a static object whose parts hold each other.</summary>
    /// <param name="Supports">Whether the intact part holds others. A broken one can too.</param>
    /// <param name="Neighbours">The numbers of the parts that it is linked to.</param>
    internal sealed record LinkedPart(int Intact, bool CanBreak, bool IsFragile, bool IsSupported, bool Supports, bool SupportsWhenBroken, int[] Neighbours);

    /// <summary>What can happen to the parts of a mesh.</summary>
    /// <param name="Damaged">The model parts that show only after damage.</param>
    /// <param name="Physics">The name of the physics of its object, which has the boxes and the connections of the parts.</param>
    internal sealed record MeshParts(HashSet<int> Damaged, List<BreakablePart> Breakable, List<LinkedPart> Linked, string? Physics);

    /// <summary>For each mesh what the first object with it has.</summary>
    internal Dictionary<string, MeshParts> Parts { get; } = new(StringComparer.OrdinalIgnoreCase);

    internal sealed record PlacedModel(string Mesh, ILinearTransform Place);

    /// <summary>Two objects in one prefab, of which the second breaks when the first is broken.</summary>
    internal List<(PlacedModel Source, PlacedModel Target)> BrokenWith { get; } = [];

    /// <summary>The buildings that can fall as a whole, each with all models of its prefab.</summary>
    internal List<(PlacedModel Model, PlacedModel[] Building)> Falls { get; } = [];

    private void AddPredestruction(IPredestructionEntityData p_Data, ILinearTransform p_Transform)
    {
        Predestructions.Add((LevelTransform.Vector(p_Transform.trans), p_Data.Radius));
    }

    private void AddParts(string p_Mesh, DataContainerBase? p_Entity)
    {
        if (p_Entity is not IGameEntityData s_Entity || Parts.ContainsKey(p_Mesh))
            return;

        var s_States = FindComponents(s_Entity.Components).OfType<IPartComponentData>()
            .Select(p_Part => (Parts: p_Part.HealthStates.Select(p_State => p_State.Get()?.PartIndex ?? uint.MaxValue).ToList(), p_Part.Transform))
            .Where(p_State => p_State.Parts.Count > 0).ToList();
        var s_Damaged = s_States.SelectMany(p_State => p_State.Parts.Skip(1)).Where(p_Part => p_Part != uint.MaxValue)
            .Except(s_States.Select(p_State => p_State.Parts[0]))
            .Select(p_Part => (int)p_Part).ToHashSet();

        // A part with a single state cannot break
        var s_IsStatic = p_Entity is IStaticModelEntityData { ExcludeFromNearbyObjectDestruction: false };
        var s_Breakable = s_States.Where(p_State => p_State.Parts.Count > 1 && p_State.Parts[0] != uint.MaxValue)
            .Select(p_State => new BreakablePart((int)p_State.Parts[0], ModelPart(p_State.Parts[1]), ModelPart(p_State.Parts[^1]), false, false, s_IsStatic, p_State.Transform));
        var s_BuildingParts = FindComponents(s_Entity.Components).OfType<IBreakablePartComponentData>().Where(p_Part => p_Part.HealthPercentage > 0 && !p_Part.Fixed)
            .Select(p_Part => new BreakablePart((int)p_Part.PartIndex, null, null, p_Part.Fragile, p_Part.DestroyNearbyStaticEntities, false, p_Part.Transform));

        List<LinkedPart> s_Linked = [];
        if (p_Entity is IStaticModelEntityData { PartLinks.Count: > 0 })
        {
            s_Linked = FindComponents(s_Entity.Components).OfType<IPartComponentData>().Where(p_Part => p_Part.HealthStates.Count > 0).Select((p_Part, i) =>
            {
                var (s_First, s_Last) = (p_Part.HealthStates[0].Get(), p_Part.HealthStates[^1].Get());
                var s_Neighbours = p_Part.PartLinks.Select(p_Link => p_Link.Get()).OfType<IPartLinkData>()
                    .Select(p_Link => (int)(p_Link.PartComponentIndex1 == i ? p_Link.PartComponentIndex2 : p_Link.PartComponentIndex1)).ToArray();
                return new LinkedPart((int)(s_First?.PartIndex ?? uint.MaxValue), p_Part.HealthStates.Count > 1, p_Part.IsFragile, p_Part.IsSupported,
                    s_First?.CanSupportOtherParts == true, s_Last?.CanSupportOtherParts == true, s_Neighbours);
            }).ToList();
        }

        var s_Physics = (p_Entity as IGamePhysicsEntityData)?.PhysicsData.Get()?.ScaledAssets.FirstOrDefault()?.Get()?.Name;
        Parts.Add(p_Mesh, new MeshParts(s_Damaged, s_Breakable.Concat(s_BuildingParts).ToList(), s_Linked, s_Physics));
    }

    private static int? ModelPart(uint p_Number) => p_Number == uint.MaxValue ? null : (int)p_Number;

    private static IEnumerable<IComponentData> FindComponents(IList<ICtrRef<IGameObjectData>> p_Components)
    {
        foreach (var s_Component in p_Components.Select(p_Component => p_Component.Get()).OfType<IComponentData>())
        {
            yield return s_Component;

            foreach (var s_Child in FindComponents(s_Component.Components))
                yield return s_Child;
        }
    }

    /// <summary>The names of the variations of the objects that have one, by their mesh and their place.</summary>
    internal Dictionary<(string Mesh, ILinearTransform Place), uint> Variations { get; } = new();

    /// <returns>The name of the mesh, or null for an object that does not show.</returns>
    private string? HandleObjectBlueprint(IObjectBlueprint p_Blueprint, ILinearTransform p_Transform, IObjectVariation? p_Variation)
    {
        var s_Object = p_Blueprint.Object.Get();
        if (s_Object is null)
        {
            m_Writer.WriteLine($"No object found for {p_Blueprint.Name}.");
            return null;
        }

        var s_MeshName = p_Blueprint.Name;

        switch (s_Object)
        {
            case IStaticModelEntityData { Visible: false } when SkipsHidden:
                return null;
            case IStaticModelEntityData s_StaticModelEntityData:
                s_MeshName = s_StaticModelEntityData.Mesh.Get()?.Name ?? s_MeshName;
                break;
            case IDynamicModelEntityData s_DynamicModelEntityData:
                s_MeshName = s_DynamicModelEntityData.Mesh.Get()?.Name ?? s_MeshName;
                break;
            case IMeshProxyEntityData s_MeshProxyEntityData:
                s_MeshName = s_MeshProxyEntityData.Mesh.Get()?.Name ?? s_MeshName;
                break;
            case IVegetationTreeEntityData s_VegetationTreeEntityData:
                s_MeshName = s_VegetationTreeEntityData.Mesh.Get()?.Name ?? s_MeshName;
                break;
            case IBreakableModelEntityData s_BreakableModelEntityData:
                s_MeshName = s_BreakableModelEntityData.Mesh.Get()?.Name ?? s_MeshName;
                break;
            case IEffectEntityData:
                // Ignored
                break;
            default:
                m_Writer.WriteLine($"ObjectBlueprintPoint: {s_Object.GetType().Name}");
                break;
        }


        m_Writer.WriteLine(
            $"ObjectBlueprint {p_Blueprint.Name} located at ({p_Transform.trans}) OBJECT: {s_Object.GetType().Name}.");

        AddParts(s_MeshName, (DataContainerBase)s_Object);
        AddLamps(s_MeshName, (DataContainerBase)s_Object, p_Transform);
        if (p_Variation is not null)
            Variations[(s_MeshName, p_Transform)] = p_Variation.NameHash;

        if (m_MeshLocations.TryGetValue(s_MeshName, out var s_MeshLocations))
        {
            s_MeshLocations.Add(p_Transform);
        }
        else
        {
            m_MeshLocations.Add(s_MeshName, new List<ILinearTransform>
            {
                p_Transform
            });
        }

        return s_MeshName;
    }

    private void HandleReferenceObjectData(IReferenceObjectData p_ReferenceObjectData, bool p_IncludeExcluded = false)
    {
        // Exclusion check
        var s_Fields = GameMode is null ? null : m_Fields.GetValueOrDefault(p_ReferenceObjectData);
        if (IsExcluded(p_ReferenceObjectData, s_Fields) && !p_IncludeExcluded)
        {
            LeftOut.Add((p_ReferenceObjectData.Blueprint.Get()?.Name ?? "", p_ReferenceObjectData.BlueprintTransform));
            m_Writer.WriteLine($"Skipping reference object data ({((DataContainerBase)p_ReferenceObjectData).InstanceId}).");
            return;
        }

        // Check to see if we have any blueprint
        if (p_ReferenceObjectData.Blueprint.Get() is null)
        {
            m_Writer.WriteLine($"Skipping blueprint data ({((DataContainerBase)p_ReferenceObjectData).InstanceId}).");
            return;
        }

        var s_BlueprintTransform = p_ReferenceObjectData.BlueprintTransform;

        // If we have a blueprint break out based on supported types
        switch (p_ReferenceObjectData.Blueprint.Get())
        {
            case IVehicleBlueprint s_VehicleBlueprint:
                HandleVehicleBlueprint(s_VehicleBlueprint, s_BlueprintTransform);
                break;
            case ISoldierBlueprint s_SoldierBlueprint:
                HandleSoldierBlueprint(s_SoldierBlueprint, s_BlueprintTransform);
                break;
            case ISpatialPrefabBlueprint s_SpatialPrefabBlueprint:
                // s_SpatialPrefabBlueprint.blueprintTransform.trans + objects.trans
                HandleSpatialPrefabBlueprint(s_SpatialPrefabBlueprint, s_BlueprintTransform, s_Fields);
                break;
            case IPrefabBlueprint s_PrefabBlueprint:
                HandlePrefabBlueprint(s_PrefabBlueprint, s_BlueprintTransform, s_Fields);
                break;
            case IObjectBlueprint s_ObjectBlueprint:
                HandleObjectBlueprint(s_ObjectBlueprint, s_BlueprintTransform, p_ReferenceObjectData.ObjectVariation.Get());
                break;
            default:
                m_Writer.WriteLine($"UNKNOWN BLUEPRINT TYPE: {p_ReferenceObjectData.Blueprint.Get()?.GetType().Name}");
                break;
        }
    }

    private void HandleRoadData(IRoadData p_RoadData)
    {
        m_Writer.WriteLine($"Parsing RoadData ({((DataContainerBase)p_RoadData).InstanceId}), PointCount: ({p_RoadData.Points.Count}).");

        // TODO: Handle RoadData points in a GLTF spline
    }

    /// <summary>The part of an object that carries a lamp. The lamp goes out when the part breaks.</summary>
    /// <param name="Part">The model part of the intact state.</param>
    internal sealed record LampHolder(string Mesh, IVec3 Place, int Part)
    {
        /// <summary>Null if the part cannot break.</summary>
        public static LampHolder? Create(string p_Mesh, ILinearTransform p_Place, IPartComponentData? p_Part) =>
            p_Part is { HealthStates.Count: > 1 } && p_Part.HealthStates[0].Get() is { PartIndex: not uint.MaxValue } s_Intact ? new LampHolder(p_Mesh, p_Place.trans, (int)s_Intact.PartIndex) : null;
    }

    private static readonly int s_Disable = (int)Frostbite.Utils.HashQuick("Disable");

    /// <summary>The object in a prefab that turns the lamp off when it breaks, or null.</summary>
    private static LampHolder? FindHolder(IPrefabBlueprint p_Blueprint, ILinearTransform p_TransformBase, ILocalLightEntityData p_Lamp)
    {
        var s_Found = from s_Connection in p_Blueprint.EventConnections
                      where s_Connection.TargetEvent.Id == s_Disable && ReferenceEquals(s_Connection.Target.Get(), p_Lamp)
                      let s_Reference = s_Connection.Source.Get() as IReferenceObjectData
                      let s_Blueprint = s_Reference?.Blueprint.Get() as IObjectBlueprint
                      let s_Object = s_Blueprint?.Object.Get() as IStaticModelEntityData
                      where s_Object is not null
                      // An object can hand on the event of one of its parts.
                      let s_Sender = s_Blueprint.EventConnections.FirstOrDefault(p_Inner => p_Inner.TargetEvent.Id == s_Connection.SourceEvent.Id)?.Source.Get() as IPartComponentData
                      orderby s_Sender is null
                      let s_Part = s_Sender ?? FindComponents(((IGameEntityData)s_Object).Components).OfType<IPartComponentData>().FirstOrDefault(p_Part => p_Part.HealthStates.Count > 1)
                      let s_Holder = LampHolder.Create(s_Object.Mesh.Get()?.Name ?? s_Blueprint.Name, LinearTransform_Mul(p_TransformBase, s_Reference.BlueprintTransform), s_Part)
                      where s_Holder is not null
                      select s_Holder;
        return s_Found.FirstOrDefault();
    }

    /// <summary>A lamp that is on.</summary>
    internal sealed record PlacedLamp(ILocalLightEntityData Data, ILinearTransform Transform, LampLoop? Loop = null, LampHolder? Holder = null);

    internal List<PlacedLamp> LocalLights { get; } = [];

    private void AddLamp(PlacedLamp p_Lamp)
    {
        if (p_Lamp.Data.Visible)
            LocalLights.Add(p_Lamp);
    }

    /// <summary>Adds the lamps that shine in the intact state of the parts of an object.</summary>
    private void AddLamps(string p_Mesh, DataContainerBase? p_Entity, ILinearTransform p_Transform)
    {
        if (p_Entity is not IGameEntityData s_Entity)
            return;

        foreach (var s_Part in FindComponents(s_Entity.Components).OfType<IPartComponentData>())
        {
            if (s_Part.HealthStates.FirstOrDefault()?.Get() is not { } s_Intact)
                continue;

            var s_Holder = p_Entity is IStaticModelEntityData ? LampHolder.Create(p_Mesh, p_Transform, s_Part) : null;
            foreach (var s_Lamp in s_Intact.Objects.Select(p_Object => p_Object.Get()).OfType<ILocalLightEntityData>())
                AddLamp(new PlacedLamp(s_Lamp, LinearTransform_Mul(LinearTransform_Mul(p_Transform, s_Part.Transform), s_Lamp.Transform), Holder: s_Holder));
        }
    }

    private void HandlePointLightEntity(IPointLightEntityData p_PointLightEntityData)
    {
        AddLamp(new PlacedLamp(p_PointLightEntityData, p_PointLightEntityData.Transform));

        m_Writer.WriteLine(
            $"PointLight: {p_PointLightEntityData.GetType().Name} located at {p_PointLightEntityData.Transform.trans}");

        var s_PointLight = new LightBuilder.Point
        {
            Color = new Vector3(p_PointLightEntityData.Color.x, p_PointLightEntityData.Color.y,
                p_PointLightEntityData.Color.z),
            Intensity = p_PointLightEntityData.Intensity,
            Name = $"Instance_{((DataContainerBase)p_PointLightEntityData).InstanceId}",
            Range = p_PointLightEntityData.Radius // Not sure if this matches 1:1
        };

        m_Lights.Add(
            new KeyValuePair<LightBuilder, ILinearTransform>(s_PointLight, p_PointLightEntityData.Transform));
    }

    private void HandleSpotLightEntity(ISpotLightEntityData p_SpotLightEntityData)
    {
        AddLamp(new PlacedLamp(p_SpotLightEntityData, p_SpotLightEntityData.Transform));

        m_Writer.WriteLine(
            $"SpotLight: {p_SpotLightEntityData.GetType().Name} located at {p_SpotLightEntityData.Transform.trans}");

        var s_SpotLight = new LightBuilder.Spot
        {
            Color = new Vector3(p_SpotLightEntityData.Color.x, p_SpotLightEntityData.Color.y,
                p_SpotLightEntityData.Color.z),
            Intensity = p_SpotLightEntityData.Intensity,
            Name = $"Instance_{((DataContainerBase)p_SpotLightEntityData).InstanceId}",
            Range = p_SpotLightEntityData.Radius // Not sure if this matches 1:1
        };

        m_Lights.Add(new KeyValuePair<LightBuilder, ILinearTransform>(s_SpotLight, p_SpotLightEntityData.Transform));
    }

    /// <summary>
    /// Helper function for parsing through WorldPartReferenceObjectData
    /// </summary>
    /// <param name="p_Data">WorldPartReferenceObjectData (from LevelData.Objects)</param>
    /// <param name="p_Writer">Output text writer</param>
    /// <param name="p_IncludeExcluded">Do we want to include WorldPartReferenceObjectData.excluded anyway?</param>
    /// <exception cref="InvalidDataException"></exception>
    private void HandleWorldPart(IWorldPartReferenceObjectData p_Data, TextWriter p_Writer,
        bool p_IncludeExcluded = false)
    {
        // Skip handling this WorldPartData if it's excluded
        if (p_Data.Excluded && !p_IncludeExcluded)
        {
            p_Writer.WriteLine($"Skipping excluded WorldPartReferenceObjectData ({((DataContainerBase)p_Data).InstanceId}).");
            return;
        }

        // Cast and check for WorldPartData
        if (p_Data.Blueprint.Get() is not IWorldPartData s_WorldPartData)
        {
            // If we did not get a WorldPartData skip it
            p_Writer.WriteLine($"WorldPartReferenceObjectData.blueprint is not WorldPartData");
#if DEBUG
            throw new InvalidDataException("WorldPartReferenceObjectData.blueprint is not WorldPartData");
#endif
            return;
        }

        // Debug logging
        p_Writer.WriteLine($"Parsing ({s_WorldPartData.Name})...");

        Add(m_Fields, FindFields(s_WorldPartData, m_Fields.GetValueOrDefault(p_Data)));

        // Iterate each object in this list
        foreach (var s_ObjectRef in s_WorldPartData.Objects)
        {
            var s_Object = s_ObjectRef.Get();
            if (s_Object is null)
                continue;

            switch (s_Object)
            {
                // TODO
                // ReferenceObjectData
                // RoadData
                case IReferenceObjectData s_ReferenceObjectData:
                    HandleReferenceObjectData(s_ReferenceObjectData);
                    break;
                case IRoadData s_RoadData:
                    HandleRoadData(s_RoadData);
                    break;
                case IPointLightEntityData s_PointLightEntityData:
                    HandlePointLightEntity(s_PointLightEntityData);
                    break;
                case ISpotLightEntityData s_SpotLightEntityData:
                    HandleSpotLightEntity(s_SpotLightEntityData);
                    break;
                case IPredestructionEntityData s_Predestruction:
                    AddPredestruction(s_Predestruction, s_Predestruction.Transform);
                    break;
                case IGeometryTriggerEntityData:
                case ISequenceEntityData:
                case IPlayerFilterEntityData:
                case IDecalEntityData:
                case IOccluderVolumeEntityData:
                case ISoldierTestEntityData:
                case ITestPointEntityData:
                case ITerrainQuadDecalData:
                    break;
                default:
                    p_Writer.WriteLine($"UNHANDLED WorldPartData.Object ({s_Object.GetType().Name}).");
                    break;
            }
        }
    }

    private void HandleSubWorld(ISubWorldReferenceObjectData p_Data, TextWriter p_Writer)
    {
        // Debug logging
        p_Writer.WriteLine($"Parsing SubWorld ({p_Data.BundleName}).");

        if (GameMode is null || !IsLoaded(p_Data, GameMode))
            return;

        // The partition of a sub-world has the name of its bundle. The blueprint reference is empty.
        var s_Partition = PartitionRegistry.Partitions.FirstOrDefault(p_Partition => p_Partition.Name.Equals(p_Data.BundleName, StringComparison.OrdinalIgnoreCase));
        if (s_Partition?.PrimaryInstance is not ISubWorldData s_SubWorld)
        {
            p_Writer.WriteLine($"No partition for SubWorld ({p_Data.BundleName}).");
            return;
        }

        Add(m_Fields, FindFields(s_SubWorld, m_Fields.GetValueOrDefault(p_Data)));
        WalkObjects(s_SubWorld);
    }

    /// <summary>
    /// The mode whose own sub-worlds are walked, without the objects that all modes have. Empty for these objects, null to skip
    /// all sub-worlds.
    /// </summary>
    internal string? GameMode { get; init; }

    /// <summary>Whether the walk also takes what the prefabs leave out or hide at the start of a round, for example ruins.</summary>
    internal bool IncludesHidden { get; init; }

    private bool SkipsHidden => GameMode is not null && !IncludesHidden;

    /// <summary>If the level loads a sub-world with itself.</summary>
    internal static bool IsLoaded(ISubWorldReferenceObjectData p_SubWorld, string p_GameMode) =>
        p_SubWorld.AutoLoad && (p_SubWorld.InclusionSettings.Get()?.Settings ?? []).All(p_Setting =>
            p_Setting.Get()?.EnabledOptions.Contains(p_GameMode, StringComparer.OrdinalIgnoreCase) == true);

    private void HandleStaticModelGroupEntity(IStaticModelGroupEntityData p_Data, TextWriter p_Writer)
    {
        // Get the physics data
        var s_PhysicsData = p_Data.PhysicsData.Get();
        if (s_PhysicsData is null)
        {
            p_Writer.WriteLine($"ERR: COULD NOT GET PHYSICS DATA FOR ({((DataContainerBase)p_Data).InstanceId}).");
            return;
        }

        // Get the physics asset
        var s_PhysicsAsset = s_PhysicsData.Asset.Get();
        if (s_PhysicsAsset is null)
        {
            p_Writer.WriteLine($"ERR: COULD NOT GET PHYSICS ASSET FOR ({((DataContainerBase)s_PhysicsData).InstanceId}).");
            return;
        }

        // Logging purposes to feed into log processing later
        p_Writer.WriteLine($"PhysicsAsset Type: {s_PhysicsAsset.GetType().Name}");

        var s_ResourceName = s_PhysicsAsset.Name;
        if (!m_Mounter.TryGetResource(s_ResourceName, out var s_Resource))
        {
            p_Writer.WriteLine($"Could not find asset ({s_ResourceName}).");
            return;
        }

        var s_HavokConverter = EngineInterfaceRegistry.Create<IHavokConverter>(m_Mounter.GetEngineType());
        var s_Transforms = s_HavokConverter.GetTransforms(s_Resource.FirstVariant, m_Mounter).ToList();
        var s_TransformIndex = 0;

        foreach (var s_MemberData in p_Data.MemberDatas)
        {
            if (s_MemberData.InstanceCount == 0)
                continue;

            var s_MeshEntityType = s_MemberData.MeshEntityType.Get();
            var s_MemberType = s_MemberData.MemberType.Get();
            string s_MeshName = string.Empty;

            switch (s_MemberType)
            {
                case IStaticModelEntityData s_StaticModelEntityData:
                    s_MeshName = s_StaticModelEntityData.Mesh.Get()?.Name ?? s_MeshName;
                    break;
            }

            switch (s_MeshEntityType)
            {
                case ICompositeMeshEntityData s_CompositeMeshEntityData:
                    s_MeshName = s_CompositeMeshEntityData.Mesh.Get()?.Name ?? s_MeshName;
                    break;
                case IRigidMeshEntityData s_RigidMeshEntityData:
                    s_MeshName = s_RigidMeshEntityData.Mesh.Get()?.Name ?? s_MeshName;
                    break;
            }
            
            AddParts(s_MeshName, (DataContainerBase)s_MemberType);

            m_MeshLocations.TryGetValue(s_MeshName, out var s_Locations);
            if (s_Locations == null) {
                s_Locations = new List<ILinearTransform>();
                m_MeshLocations.Add(s_MeshName, s_Locations);
            }

            for (var s_Index = 0; s_Index < s_MemberData.InstanceCount; s_Index++)
            {
                if (s_MemberData.InstanceTransforms.Count > s_Index)
                {
                    s_Locations.Add(s_MemberData.InstanceTransforms[s_Index]);
                }
                else
                {
                    var s_hkpTransform = s_Transforms[s_TransformIndex];
                    var s_Transform = ToLinearTransform(s_hkpTransform.Rotation, s_hkpTransform.Position);
                    s_Locations.Add(s_Transform);
                    s_TransformIndex++;
                }

                AddLamps(s_MeshName, (DataContainerBase)s_MemberType, s_Locations[^1]);
                if (s_Index < s_MemberData.InstanceObjectVariation.Count && s_MemberData.InstanceObjectVariation[s_Index] != 0)
                    Variations[(s_MeshName, s_Locations[^1])] = s_MemberData.InstanceObjectVariation[s_Index];
            }
        }
    }

    /// <summary>
    /// Runs the level walk and hands back where each mesh is placed, without building geometry.
    /// The placements are gathered by the same handlers ExportLevelMesh uses, so StaticModelGroup
    /// instances -- the ones whose transforms live in the Havok physics data -- are included.
    /// </summary>
    internal bool ExportLevelPlacements(string p_LevelPartitionName,
        out Dictionary<string, List<ILinearTransform>>? p_OutPlacements)
    {
        p_OutPlacements = null;

        if (!WalkLevel(p_LevelPartitionName))
            return false;

        p_OutPlacements = m_MeshLocations;

        return true;
    }

    /// <summary>
    /// Walks a level's objects and fills m_MeshLocations / m_Lights. Shared by the mesh export and
    /// the placement export, which differ only in what they do afterwards.
    /// </summary>
    private bool WalkLevel(string p_LevelPartitionName)
    {
        if (!PartitionRegistry.Partitions.Any())
            PartitionRegistry.ParseAndRegisterAllPartitions(m_Mounter!);

        m_Lights.Clear();
        m_MeshLocations.Clear();

        var s_LevelPartition = PartitionRegistry.Partitions.FirstOrDefault(p_Partition =>
            p_Partition.Name.Equals(p_LevelPartitionName, StringComparison.InvariantCultureIgnoreCase));

        if (s_LevelPartition is null)
        {
            m_Writer.WriteLine($"Partition {p_LevelPartitionName} not found.");
            return false;
        }

        if (s_LevelPartition.PrimaryInstance is not ILevelData s_LevelData)
        {
            m_Writer.WriteLine($"Partition {p_LevelPartitionName} LevelData not found.");
            return false;
        }

        m_Writer.WriteLine($"Level {s_LevelData.LevelDescription.Name} MP: {s_LevelData.LevelDescription.IsMultiplayer}");

        Add(m_Fields, FindFields(s_LevelData, null));
        if (string.IsNullOrEmpty(GameMode))
        {
            WalkObjects(s_LevelData);
            return true;
        }

        foreach (var s_SubWorld in s_LevelData.Objects.Select(p_Object => p_Object.Get()).OfType<ISubWorldReferenceObjectData>())
        {
            if (!IsLoaded(s_SubWorld, string.Empty))
                HandleSubWorld(s_SubWorld, m_Writer);
        }

        return true;
    }

    private void WalkObjects(ISubWorldData p_World)
    {
        foreach (var s_LevelObjects in p_World.Objects)
        {
            var s_LevelObject = s_LevelObjects.Get();

            if (s_LevelObject is null)
                continue;

            switch (s_LevelObject)
            {
                case IWorldPartReferenceObjectData s_WorldPartReference:
                    HandleWorldPart(s_WorldPartReference, m_Writer);
                    break;
                case ISubWorldReferenceObjectData s_SubWorldReference:
                    HandleSubWorld(s_SubWorldReference, m_Writer);
                    break;
                case IStaticModelGroupEntityData s_StaticModelGroup:
                    HandleStaticModelGroupEntity(s_StaticModelGroup, m_Writer);
                    break;
                case IReferenceObjectData s_Reference when GameMode is not null:
                    HandleReferenceObjectData(s_Reference);
                    break;
                case IPredestructionEntityData s_Predestruction:
                    AddPredestruction(s_Predestruction, s_Predestruction.Transform);
                    break;
                default:
                    m_Writer.WriteLine($"UNKNOWN LEVEL OBJECT: {s_LevelObject.GetType().Name}");
                    break;
            }
        }
    }

    internal bool ExportLevelMesh(string p_LevelPartitionName, out SceneBuilder? p_OutSceneBuilder, FileInfo? p_HavokTransforms = null)
    {
        // Required
        p_OutSceneBuilder = null;
        
        if (!WalkLevel(p_LevelPartitionName))
            return false;

        // Create a new scene
        var s_SceneBuilder = new SceneBuilder(p_LevelPartitionName);

        // Iterate and add all the lights
        foreach (var s_LightBuilder in m_Lights)
        {
            // No fucking clue if this is correct
            s_SceneBuilder.AddLight(s_LightBuilder.Key, BasisToMatrix(s_LightBuilder.Value));
        }
        
        // Go through all mesh transforms
        foreach (var s_MeshPair in m_MeshLocations)
        {
            // Try and get the MeshSet resource
            if (!m_Mounter.TryGetResource(s_MeshPair.Key, out var s_Resource))
            {
                m_Writer.WriteLine($"Skipping {s_MeshPair.Key} could not find resource.");
                continue;
            }

            var s_Codec = EngineInterfaceRegistry.Create<IMeshSetCodec>(m_Mounter.GetEngineType());
            var s_MeshBuilders = MeshExporter.Meshes(s_Codec.Decode(MeshSetPayload.Read(s_Resource.FirstVariant)), m_Mounter);
            if (s_MeshBuilders.Count == 0)
            {
                m_Writer.WriteLine($"Skipping {s_MeshPair.Key} NO MESHES WERE BUILT");
                continue;
            }

            foreach (var s_Location in s_MeshPair.Value)
            {
                // No fucking clue if this is correct
                foreach (var s_MeshBuilder in s_MeshBuilders)
                    s_SceneBuilder.AddRigidMesh(s_MeshBuilder, BasisToMatrix(s_Location));
            }
        }

        p_OutSceneBuilder = s_SceneBuilder;
        return true;
    }

    private static AffineTransform BasisToMatrix(ILinearTransform p_Transform)
    {
        var s_Quat = RimeMath.FromUpRightForward(new Vector3(p_Transform.up.x, p_Transform.up.y, p_Transform.up.z),
            new Vector3(p_Transform.right.x, p_Transform.right.y, p_Transform.right.z),
            new Vector3(p_Transform.forward.x, p_Transform.forward.y, p_Transform.forward.z));

        return new AffineTransform(s_Quat, new Vector3(p_Transform.trans.x, p_Transform.trans.y, p_Transform.trans.z));
    }
}