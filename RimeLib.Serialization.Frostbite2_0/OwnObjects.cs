using System.Collections.Generic;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>The objects a converted level needs that its source has as something else, made from nothing.</summary>
internal static class OwnObjects
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    /// <summary>A particle's lifetime in seconds that no round outlasts.</summary>
    private const float c_Endless = 10000;

    /// <summary>
    /// An emitter that is only a light, in the partition. The light is on only while the emitter has a particle, so it has
    /// one, without size, texture or speed, that outlasts the light and goes with the emitter.
    /// </summary>
    public static IEmitterDocument Light(DatabasePartition p_Partition, string p_Name, string p_Key, EffectLight p_Light)
    {
        var s_Age = s_Types.CreateEmpty<IUpdateAgeData>(p_New => { p_New.EvaluatorInput = EmittableField.EfNormTime; p_New.Lifetime = p_Light.Loops ? c_Endless : 2 * p_Light.Lifetime; });
        IProcessorData[] s_Processors =
        [
            s_Age,
            s_Types.CreateEmpty<ISpawnRateData>(p_New => { p_New.EvaluatorInput = EmittableField.EfOne; p_New.SpawnRate = 15; p_New.TrailSegmentLength = 5; }),
            s_Types.CreateEmpty<ISpawnSpeedData>(p_New => p_New.EvaluatorInput = EmittableField.EfOne),
            s_Types.CreateEmpty<ISpawnSizeData>(p_New => p_New.EvaluatorInput = EmittableField.EfOne),
            s_Types.CreateEmpty<IUpdateTextureCoordsData>(p_New =>
            {
                p_New.EvaluatorInput = EmittableField.EfNormTime;
                p_New.TextureInfo1 = s_Types.CreateEmpty<IEmitterTextureInfo>(p_EmitterTextureInfo => { p_EmitterTextureInfo.NormalmapName = "Systems/Emitter/DefaultNormalmap"; p_EmitterTextureInfo.AnimationFrameCount = 1; p_EmitterTextureInfo.AnimationFrameColumnCount = 1; });
                p_New.TextureBlendValue = 1;
            }),
            s_Types.CreateEmpty<IUpdateTransparencyData>(p_New => p_New.EvaluatorInput = EmittableField.EfNormTime),
            s_Types.CreateEmpty<IUpdateColorData>(p_New => { p_New.EvaluatorInput = EmittableField.EfNormTime; p_New.Color = One(); }),
            s_Types.CreateEmpty<IUpdateSizeData>(p_New => p_New.EvaluatorInput = EmittableField.EfNormTime),
            s_Types.CreateEmpty<IUpdateOrientationData>(p_New => p_New.EvaluatorInput = EmittableField.EfNormTime),
            s_Types.CreateEmpty<IUpdateClipScaleData>(p_New => { p_New.EvaluatorInput = EmittableField.EfNormTime; p_New.Lookup = Whole(); }),
            s_Types.CreateEmpty<IUpdateLinearVelocityData>(p_New => p_New.EvaluatorInput = EmittableField.EfNormTime),
            s_Types.CreateEmpty<ISpawnDirectionData>(p_New => p_New.EvaluatorInput = EmittableField.EfOne),
        ];
        foreach (var s_Processor in s_Processors)
        {
            s_Processor.Enable = true;
            s_Processor.DefaultValues = s_Processor is ISpawnDirectionData ? new Vec4 { y = 1 } : s_Processor is IUpdateTextureCoordsData ? new Vec4 { x = 1 } : new Vec4 { x = 1, y = 1, z = 1, w = 1 };
            Add(p_Partition, p_Key, s_Processor);
        }
        for (var i = 1; i < s_Processors.Length; ++i)
            s_Processors[i - 1].NextProcessor = To<IProcessorData>(p_Partition, s_Processors[i]);

        var s_Template = Add(p_Partition, p_Key, s_Types.CreateEmpty<IEmitterTemplateData>(p_New =>
        {
            p_New.Name = p_Name;
            p_New.RootProcessor = To<IProcessorData>(p_Partition, s_Age);
            p_New.ActAsPointLight = true;
            p_New.PointLightColor = new Vec3 { x = p_Light.Color.X, y = p_Light.Color.Y, z = p_Light.Color.Z };
            p_New.PointLightRadius = p_Light.Radius;
            p_New.PointLightIntensity = new Vec4 { x = p_Light.Curve.X, y = p_Light.Curve.Y, z = p_Light.Curve.Z, w = p_Light.Curve.W };
            // The engine takes the pivot along the world's axes; the entity is where the light is.
            p_New.PointLightPivot = new Vec3();
            p_New.PointLightMinClamp = p_Light.Range.Item1;
            p_New.PointLightMaxClamp = p_Light.Range.Item2;
            p_New.PointLightRandomIntensityMin = p_Light.Random.Item1;
            p_New.PointLightRandomIntensityMax = p_Light.Random.Item2;
            p_New.Lifetime = p_Light.Lifetime;
            p_New.RepeatParticleSpawning = p_Light.Loops;
            p_New.KillParticlesWithEmitter = true;
            p_New.MaxCount = 1;
            p_New.TimeScale = 1;
            p_New.EmittableType = EmittableType.ScreenAlignedQuad;
            p_New.ZOcclusionLookup = [.. new float[33]];
            p_New.DistanceScaleNearValue = 1;
            p_New.DistanceScaleFarValue = 2;
            p_New.DistanceScaleLength = 10;
            p_New.GlobalLocalNormalBlendFactor = 0.5f;
            p_New.LightWrapAroundFactor = 0.5f;
            p_New.LightMultiplier = 1;
            p_New.MinScreenArea = 1;
            p_New.ParticleCullingFactor = 0.8f;
        }));
        return Add(p_Partition, p_Key, s_Types.CreateEmpty<IEmitterDocument>(p_New => { p_New.Name = p_Name; p_New.RootProcessor = To<IProcessorData>(p_Partition, s_Age); p_New.TemplateData = To<IEmitterTemplateData>(p_Partition, s_Template); }));
    }

    /// <summary>
    /// A partition with a static object that is only its physics, of one part that nothing breaks. It has a mesh, which is not
    /// drawn, as the engine reads that of any static model without a check.
    /// </summary>
    public static DatabasePartition Collision(string p_Name, GUID p_Guid, string p_Physics, ICtrRef<IMeshAsset> p_Mesh)
    {
        var s_Partition = new DatabasePartition { Name = p_Name, PartitionGuid = p_Guid };
        const string c_Key = nameof(Collision);
        var s_State = Add(s_Partition, c_Key, s_Types.CreateEmpty<IHealthStateData>(p_New =>
        {
            p_New.Health = 100;
            p_New.PhysicsEnabled = true;
            p_New.CopyDamageToBanger = true;
            p_New.CanSupportOtherParts = true;
        }));
        var s_Part = Add(s_Partition, c_Key, s_Types.CreateEmpty<IPartComponentData>(p_New =>
        {
            p_New.Transform = Identity();
            p_New.IndexInBlueprint = 1;
            p_New.IsEventConnectionTarget = 3;
            p_New.IsPropertyConnectionTarget = 3;
            p_New.IsNetworkable = true;
        }));
        s_Part.HealthStates.Add(To<IHealthStateData>(s_Partition, s_State));

        var s_Asset = Add(s_Partition, c_Key, s_Types.CreateEmpty<IHavokAsset>(p_New => { p_New.Name = p_Physics; p_New.Scale = 1; }));
        // What has no value of its own here takes the material's.
        const float c_FromMaterial = 1000010;
        var s_Physics = Add(s_Partition, c_Key, s_Types.CreateEmpty<IPhysicsEntityData>(p_New =>
        {
            p_New.IndexInBlueprint = 0xFFFF;
            p_New.IsEventConnectionTarget = 3;
            p_New.IsPropertyConnectionTarget = 3;
            p_New.InertiaModifier = One();
            p_New.Mass = c_FromMaterial;
            p_New.Restitution = c_FromMaterial;
            p_New.Friction = c_FromMaterial;
            p_New.LinearVelocityDamping = -1;
            p_New.AngularVelocityDamping = -1;
        }));
        s_Physics.ScaledAssets.Add(To<IHavokAsset>(s_Partition, s_Asset));
        // One for what runs into it and one for what is shot at it.
        foreach (var s_Type in new[] { RigidBodyType.RBTypeCollision, RigidBodyType.RBTypeRaycast })
            s_Physics.RigidBodies.Add(To<IRigidBodyData>(s_Partition, Add(s_Partition, $"{c_Key}/{s_Type}", s_Types.CreateEmpty<IRigidBodyData>(p_New =>
            {
                p_New.RigidBodyType = s_Type;
                p_New.InertiaModifier = One();
                p_New.Restitution = 0.4f;
                p_New.Friction = 0.5f;
                p_New.LinearVelocityDamping = -1;
                p_New.AngularVelocityDamping = -1;
                p_New.MotionType = RigidBodyMotionType.RigidBodyMotionType_Fixed;
                p_New.QualityType = RigidBodyQualityType.RigidBodyQualityType_Invalid;
                p_New.CollisionLayer = RigidBodyCollisionLayer.RigidBodyCollisionLayer_Invalid;
            }))));

        var s_Model = Add(s_Partition, c_Key, s_Types.CreateEmpty<IStaticModelEntityData>(p_New =>
        {
            p_New.Transform = Identity();
            p_New.IndexInBlueprint = 0;
            p_New.IsEventConnectionTarget = 2;
            p_New.IsPropertyConnectionTarget = 2;
            ((IGameEntityData)p_New).Enabled = true;
            p_New.RuntimeComponentCount = 1;
            p_New.PhysicsData = To<IPhysicsEntityData>(s_Partition, s_Physics);
            p_New.Mesh = p_Mesh;
            p_New.Visible = false;
            p_New.ExcludeFromNearbyObjectDestruction = true;
        }));
        ((IGameEntityData)s_Model).Components.Add(new SharedRef<IGameObjectData>(p_Guid, ((DataContainerBase)s_Part).InstanceId));
        s_Model.NetworkInfo.PartNetworkIdRanges.Add(s_Types.CreateEmpty<IIndexRange>(p_New => { p_New.First = uint.MaxValue; p_New.Last = uint.MaxValue; }));
        s_Model.PhysicsPartInfos.Add(s_Types.CreateEmpty<IPhysicsPartInfo>());

        var s_Blueprint = Add(s_Partition, c_Key, s_Types.CreateEmpty<IObjectBlueprint>(p_New => p_New.Name = p_Name));
        s_Blueprint.Object.SetValue(new CtrRefBase(p_Guid, ((DataContainerBase)s_Model).InstanceId));
        s_Partition.PrimaryInstanceGuid = ((DataContainerId.Guid)((DataContainerBase)s_Blueprint).InstanceId).Id;
        return s_Partition;
    }

    private static T Add<T>(DatabasePartition p_Partition, string p_Key, T p_Instance) where T : class
    {
        var s_Id = PartitionConversion.Derived(p_Partition.PartitionGuid, $"{p_Key}/{p_Instance.GetType().Name}");
        var s_Instance = (DataContainerBase)(object)p_Instance;
        s_Instance.InstanceId = new DataContainerId.Guid(s_Id);
        p_Partition.InstanceMap.Add(new DataContainerId.Guid(s_Id), s_Instance);
        return p_Instance;
    }

    private static SharedRef<T> To<T>(DatabasePartition p_Partition, IDataContainer p_Instance) where T : class => new(p_Partition.PartitionGuid, ((DataContainerBase)p_Instance).InstanceId);

    private static Vec3 One() => new() { x = 1, y = 1, z = 1 };

    private static LinearTransform Identity() => new() { right = new Vec3 { x = 1 }, up = new Vec3 { y = 1 }, forward = new Vec3 { z = 1 }, trans = new Vec3() };

    /// <summary>The part of its texture a particle has a frame of: all of it, by its corners.</summary>
    private static List<short> Whole()
    {
        var s_Lookup = new List<short>();
        for (var i = 0; i < 132; ++i)
            s_Lookup.Add(short.MaxValue);
        return s_Lookup;
    }
}
