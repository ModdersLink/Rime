using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Mesh;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public sealed class VehicleReferenceExporter : IVehicleReferenceExporter
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public VehicleReference Export(IEngineMounter p_Mounter, VehicleReferenceRequest p_Request)
    {
        var s_Vehicle = WeaponReferenceExporter.Partition(p_Mounter, p_Request.Subject).Instances.OfType<IVehicleEntityData>().FirstOrDefault()
            ?? throw new BuildException(BuildError.InvalidInput, $"{p_Request.Subject} holds no vehicle.", Field: "subject");

        var s_Partitions = new Dictionary<GUID, DatabasePartitionBase>();
        T? Get<T>(CtrRefBase p_Reference) where T : class
        {
            if (!s_Partitions.TryGetValue(p_Reference.PartitionGuid, out var s_Partition))
            {
                if (!p_Mounter.TryGetPartitionByGuid(p_Reference.PartitionGuid, out var s_Name, out _))
                    return null;
                s_Partition = s_Partitions[p_Reference.PartitionGuid] = WeaponReferenceExporter.Partition(p_Mounter, s_Name);
            }

            return s_Partition.FindInstance(p_Reference.InstanceId) as T;
        }

        // The guns of a tank are at the turret. Their flash is at the end of the barrel.
        Matrix4x4 EndOfBarrel(IWeaponComponentData p_Gun, Matrix4x4 p_Place) =>
            Get<IWeaponFiringData>((CtrRefBase)p_Gun.WeaponFiring) is { } s_Firing && Get<IFiringFunctionData>((CtrRefBase)s_Firing.PrimaryFire) is { FireEffects3p: [var s_Flash, ..] }
                ? Matrix4x4.CreateTranslation(0, 0, System.Math.Max(s_Flash.Offset.z, 0)) * p_Place
                : p_Place;

        var s_Components = new List<VehicleReferenceComponent>();
        var s_Places = new Dictionary<int, Matrix4x4>();
        void Add(IList<ICtrRef<IGameObjectData>> p_References, int p_Parent, Matrix4x4 p_Above)
        {
            foreach (var s_Component in p_References.Select(p_R => Get<IComponentData>((CtrRefBase)p_R)).OfType<IComponentData>())
            {
                var s_Place = LevelTransform.Matrix(s_Component.Transform) * p_Above;
                var s_Index = s_Component switch
                {
                    IRotorComponentData s_Rotor => s_Rotor.LowRpmModel.PartIndex,
                    IPartComponentData { HealthStates: [var s_State, ..] } => Get<IHealthStateData>((CtrRefBase)s_State)?.PartIndex,
                    _ => null
                };
                int? s_Number = s_Index is { } s_Drawn and not uint.MaxValue ? (int)s_Drawn : null;
                if (s_Number != null)
                    s_Places.TryAdd(s_Number.Value, s_Place);

                var s_Shown = s_Component is IWeaponComponentData s_Gun ? EndOfBarrel(s_Gun, s_Place) : s_Place;
                s_Components.Add(new VehicleReferenceComponent(s_Component.GetType().Name, p_Parent, s_Number,
                [
                    s_Shown.M11, s_Shown.M12, s_Shown.M13, s_Shown.M21, s_Shown.M22, s_Shown.M23,
                    s_Shown.M31, s_Shown.M32, s_Shown.M33, s_Shown.M41, s_Shown.M42, s_Shown.M43
                ], (s_Component as IEntryComponentData)?.EntryOrderNumber));
                Add(s_Component.Components, s_Components.Count - 1, s_Place);
            }
        }

        Add(((IGameEntityData)s_Vehicle).Components, -1, Matrix4x4.Identity);

        p_Mounter.MountChunkSuperbundles();
        if (Get<IMeshAsset>((CtrRefBase)s_Vehicle.Mesh)?.Name is not { } s_Mesh || WeaponReferenceExporter.FirstLod(p_Mounter, s_Mesh) is not { } s_Lod)
            throw new BuildException(BuildError.NotFound, "The level has no data for the model of the vehicle.");

        return new VehicleReference(WeaponReference.CurrentVersion, p_Request.Subject, s_Components, MeshExporter.ToPartsModel(s_Lod, s_Places).WriteGLB().ToArray());
    }
}
