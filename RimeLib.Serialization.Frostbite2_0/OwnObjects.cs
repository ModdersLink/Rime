using System.Collections.Generic;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>The objects a converted level needs that its source has as something else, made from nothing.</summary>
internal static class OwnObjects
{
    /// <summary>A particle's lifetime in seconds that no round outlasts.</summary>
    private const float c_Endless = 10000;

    /// <summary>
    /// An emitter that is only a light, in the partition. The light is on only while the emitter has a particle, so it has
    /// one, without size, texture or speed, that outlasts the light and goes with the emitter.
    /// </summary>
    public static EmitterDocument Light(DatabasePartition p_Partition, string p_Name, string p_Key, EffectLight p_Light)
    {
        var s_Age = new UpdateAgeData { EvaluatorInput = EmittableField.EfNormTime, Lifetime = p_Light.Loops ? c_Endless : 2 * p_Light.Lifetime };
        ProcessorData[] s_Processors =
        [
            s_Age,
            new SpawnRateData { EvaluatorInput = EmittableField.EfOne, SpawnRate = 15, TrailSegmentLength = 5 },
            new SpawnSpeedData { EvaluatorInput = EmittableField.EfOne },
            new SpawnSizeData { EvaluatorInput = EmittableField.EfOne },
            new UpdateTextureCoordsData
            {
                EvaluatorInput = EmittableField.EfNormTime,
                TextureInfo1 = new EmitterTextureInfo { NormalmapName = "Systems/Emitter/DefaultNormalmap", AnimationFrameCount = 1, AnimationFrameColumnCount = 1 },
                TextureBlendValue = 1,
            },
            new UpdateTransparencyData { EvaluatorInput = EmittableField.EfNormTime },
            new UpdateColorData { EvaluatorInput = EmittableField.EfNormTime, Color = One() },
            new UpdateSizeData { EvaluatorInput = EmittableField.EfNormTime },
            new UpdateOrientationData { EvaluatorInput = EmittableField.EfNormTime },
            new UpdateClipScaleData { EvaluatorInput = EmittableField.EfNormTime, Lookup = Whole() },
            new UpdateLinearVelocityData { EvaluatorInput = EmittableField.EfNormTime },
            new SpawnDirectionData { EvaluatorInput = EmittableField.EfOne },
        ];
        foreach (var s_Processor in s_Processors)
        {
            s_Processor.Enable = true;
            s_Processor.DefaultValues = s_Processor is SpawnDirectionData ? new Vec4 { y = 1 } : s_Processor is UpdateTextureCoordsData ? new Vec4 { x = 1 } : new Vec4 { x = 1, y = 1, z = 1, w = 1 };
            Add(p_Partition, p_Key, s_Processor);
        }
        for (var i = 1; i < s_Processors.Length; ++i)
            s_Processors[i - 1].NextProcessor = To<ProcessorData>(p_Partition, s_Processors[i]);

        var s_Template = Add(p_Partition, p_Key, new EmitterTemplateData
        {
            Name = p_Name,
            RootProcessor = To<ProcessorData>(p_Partition, s_Age),
            ActAsPointLight = true,
            PointLightColor = new Vec3 { x = p_Light.Color.X, y = p_Light.Color.Y, z = p_Light.Color.Z },
            PointLightRadius = p_Light.Radius,
            PointLightIntensity = new Vec4 { x = p_Light.Curve.X, y = p_Light.Curve.Y, z = p_Light.Curve.Z, w = p_Light.Curve.W },
            // The engine takes the pivot along the world's axes; the entity is where the light is.
            PointLightPivot = new Vec3(),
            PointLightMinClamp = p_Light.Range.Item1,
            PointLightMaxClamp = p_Light.Range.Item2,
            PointLightRandomIntensityMin = p_Light.Random.Item1,
            PointLightRandomIntensityMax = p_Light.Random.Item2,
            Lifetime = p_Light.Lifetime,
            RepeatParticleSpawning = p_Light.Loops,
            KillParticlesWithEmitter = true,
            MaxCount = 1,
            TimeScale = 1,
            EmittableType = EmittableType.ScreenAlignedQuad,
            ZOcclusionLookup = [.. new float[33]],
            DistanceScaleNearValue = 1,
            DistanceScaleFarValue = 2,
            DistanceScaleLength = 10,
            GlobalLocalNormalBlendFactor = 0.5f,
            LightWrapAroundFactor = 0.5f,
            LightMultiplier = 1,
            MinScreenArea = 1,
            ParticleCullingFactor = 0.8f,
        });
        return Add(p_Partition, p_Key, new EmitterDocument { Name = p_Name, RootProcessor = To<ProcessorData>(p_Partition, s_Age), TemplateData = To<EmitterTemplateData>(p_Partition, s_Template) });
    }

    /// <summary>
    /// A partition with a static object that is only its physics, of one part that nothing breaks. It has a mesh, which is not
    /// drawn, as the engine reads that of any static model without a check.
    /// </summary>
    public static DatabasePartition Collision(string p_Name, GUID p_Guid, string p_Physics, CtrRef<MeshAsset> p_Mesh)
    {
        var s_Partition = new DatabasePartition { Name = p_Name, PartitionGuid = p_Guid };
        const string c_Key = nameof(Collision);
        var s_State = Add(s_Partition, c_Key, new HealthStateData { Health = 100, PhysicsEnabled = true, CopyDamageToBanger = true, CanSupportOtherParts = true });
        var s_Part = Add(s_Partition, c_Key, new PartComponentData { Transform = Identity(), IndexInBlueprint = 1, IsEventConnectionTarget = 3, IsPropertyConnectionTarget = 3, IsNetworkable = true });
        s_Part.HealthStates.Add(To<HealthStateData>(s_Partition, s_State));

        var s_Asset = Add(s_Partition, c_Key, new HavokAsset { Name = p_Physics, Scale = 1 });
        // What has no value of its own here takes the material's.
        const float c_FromMaterial = 1000010;
        var s_Physics = Add(s_Partition, c_Key, new PhysicsEntityData
        {
            IndexInBlueprint = 0xFFFF, IsEventConnectionTarget = 3, IsPropertyConnectionTarget = 3, InertiaModifier = One(),
            Mass = c_FromMaterial, Restitution = c_FromMaterial, Friction = c_FromMaterial, LinearVelocityDamping = -1, AngularVelocityDamping = -1,
        });
        s_Physics.ScaledAssets.Add(To<HavokAsset>(s_Partition, s_Asset));
        // One for what runs into it and one for what is shot at it.
        foreach (var s_Type in new[] { RigidBodyType.RBTypeCollision, RigidBodyType.RBTypeRaycast })
            s_Physics.RigidBodies.Add(To<RigidBodyData>(s_Partition, Add(s_Partition, $"{c_Key}/{s_Type}", new RigidBodyData
            {
                RigidBodyType = s_Type, InertiaModifier = One(), Restitution = 0.4f, Friction = 0.5f, LinearVelocityDamping = -1, AngularVelocityDamping = -1,
                MotionType = RigidBodyMotionType.RigidBodyMotionType_Fixed, QualityType = RigidBodyQualityType.RigidBodyQualityType_Invalid,
                CollisionLayer = RigidBodyCollisionLayer.RigidBodyCollisionLayer_Invalid,
            })));

        var s_Model = Add(s_Partition, c_Key, new StaticModelEntityData
        {
            Transform = Identity(), IndexInBlueprint = 0, IsEventConnectionTarget = 2, IsPropertyConnectionTarget = 2, Enabled = true, RuntimeComponentCount = 1,
            PhysicsData = To<PhysicsEntityData>(s_Partition, s_Physics), Mesh = p_Mesh, Visible = false, ExcludeFromNearbyObjectDestruction = true,
        });
        s_Model.Components.AddRef(new CtrRefBase(p_Guid, s_Part.InstanceId));
        s_Model.NetworkInfo.PartNetworkIdRanges.Add(new IndexRange { First = uint.MaxValue, Last = uint.MaxValue });
        s_Model.PhysicsPartInfos.Add(new PhysicsPartInfo());

        var s_Blueprint = Add(s_Partition, c_Key, new ObjectBlueprint { Name = p_Name });
        s_Blueprint.Object.SetValue(p_Guid, s_Model.InstanceId);
        s_Partition.PrimaryInstanceGuid = ((DataContainerId.Guid)s_Blueprint.InstanceId).Id;
        return s_Partition;
    }

    private static T Add<T>(DatabasePartition p_Partition, string p_Key, T p_Instance) where T : DataContainer
    {
        var s_Id = PartitionConversion.Derived(p_Partition.PartitionGuid, $"{p_Key}/{p_Instance.GetType().Name}");
        p_Instance.InstanceId = new DataContainerId.Guid(s_Id);
        p_Partition.InstanceMap.Add(s_Id, p_Instance);
        return p_Instance;
    }

    private static CtrRef<T> To<T>(DatabasePartition p_Partition, DataContainer p_Instance) where T : DataContainerBase => new(p_Partition.PartitionGuid, p_Instance.InstanceId);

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
