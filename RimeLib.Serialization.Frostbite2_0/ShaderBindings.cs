using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// The shaders of Frostbite 2 mesh materials that set their shader inline; a vector array
/// parameter counts as a vector one.
/// </summary>
public class ShaderBindings : IShaderBindings
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IEnumerable<MaterialBinding> Materials(DatabasePartitionBase p_Partition) =>
        InlineMaterials(p_Partition).Select(p_M => new MaterialBinding(
            new InstanceRef(p_Partition.PartitionGuid, ((DataContainerId.Guid)p_M.Container.InstanceId).Id), Ref(p_M.Shader.Shader), Parameters(p_M.Shader)));

    public IReadOnlyList<InstanceRef> MeshMaterials(DatabasePartitionBase p_Partition) =>
        p_Partition.PrimaryInstance is IMeshAsset s_Mesh ? s_Mesh.Materials.Select(p_M => Ref(p_M)).ToList() : [];

    public IEnumerable<InstanceRef> EdgeModelMeshes(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.OfType<IEdgeModelComponentData>().SelectMany(p_C => p_C.RigidMeshes).Where(p_M => !p_M.IsNull()).Select(p_M => Ref(p_M));

    public IEnumerable<InstanceRef> MeshlessShaders(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.SelectMany(p_I => p_I switch
        {
            IDecalEntityData { Shader: ICtrRef<ISurfaceShaderBaseAsset> s_Decal } => [s_Decal],
            ILensFlareEntityData s_Flare => s_Flare.Elements.Select(p_E => p_E.Shader switch
            {
                ICtrRef<ISurfaceShaderBaseAsset> s_Shader => s_Shader,
                ISurfaceShaderInstanceDataStruct s_Instance => s_Instance.Shader,
                _ => null!,
            }),
            ISunFlareComponentData s_Sun => [s_Sun.Element1Shader, s_Sun.Element2Shader, s_Sun.Element3Shader, s_Sun.Element4Shader, s_Sun.Element5Shader],
            IScreenEffectComponentData s_Effect => [s_Effect.Shader],
            _ => Enumerable.Empty<ICtrRef<ISurfaceShaderBaseAsset>>(),
        }).Where(p_S => !p_S.IsNull()).Select(p_S => Ref(p_S)).Distinct();

    public IEnumerable<(InstanceRef Mesh, InstanceRef Material, InstanceRef Variation)> MaterialVariations(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.OfType<IMeshVariationDatabaseEntry>()
            .Where(p_E => !p_E.Mesh.IsNull())
            .SelectMany(p_E => p_E.Materials
                .Where(p_M => !p_M.Material.IsNull() && !p_M.MaterialVariation.IsNull())
                .Select(p_M => (Ref(p_E.Mesh), Ref(p_M.Material), Ref(p_M.MaterialVariation))));

    public InstanceRef? VariationShader(DatabasePartitionBase p_Partition, InstanceRef p_Variation) =>
        p_Partition.Instances.OfType<IMeshMaterialVariation>()
            .FirstOrDefault(p_V => ((DataContainerBase)p_V).InstanceId is DataContainerId.Guid s_Id && s_Id.Id == p_Variation.Instance) is { } s_Variation
            && !s_Variation.Shader.Shader.IsNull()
            ? Ref(s_Variation.Shader.Shader)
            : null;

    public IEnumerable<(InstanceRef Material, IEnumerable<string> Textures)> VariationTextures(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.OfType<IMeshVariationDatabaseEntry>()
            .SelectMany(p_E => p_E.Materials)
            .Where(p_M => !p_M.Material.IsNull())
            .Select(p_M => (Ref(p_M.Material), p_M.TextureParameters.Select(p_P => p_P.ParameterName)));

    public IReadOnlyList<InstanceRef?> MeshShaders(DatabasePartitionBase p_Partition)
    {
        if (p_Partition.PrimaryInstance is not IMeshAsset s_Mesh)
            return [];

        return s_Mesh.Materials.Select(p_Ref => p_Partition.Instances.OfType<IMeshMaterial>()
                .FirstOrDefault(p_M => ((DataContainerBase)p_M).InstanceId.Equals(p_Ref.InstanceId)) is { } s_Material && !s_Material.Shader.Shader.IsNull()
                ? Ref(s_Material.Shader.Shader)
                : null)
            .ToList();
    }

    public IReadOnlyList<string> Rebind(DatabasePartitionBase p_Partition, IReadOnlyDictionary<InstanceRef, ShaderStandIn> p_StandIns)
    {
        var s_Dropped = new List<string>();
        foreach (var s_Material in InlineMaterials(p_Partition))
        {
            var s_Shader = s_Material.Shader;
            if (!p_StandIns.TryGetValue(Ref(s_Shader.Shader), out var s_StandIn))
                continue;

            s_Shader.Shader.SetValue(new CtrRefBase(s_StandIn.Shader.Partition, new DataContainerId.Guid(s_StandIn.Shader.Instance)));
            var s_Takes = s_StandIn.Takes;
            s_Dropped.AddRange(Drop(s_Shader.TextureParameters, p_P => p_P.ParameterName, s_Takes.Textures));
            s_Dropped.AddRange(Drop(s_Shader.VectorParameters, p_P => p_P.ParameterName, s_Takes.Vectors));
            s_Dropped.AddRange(Drop(s_Shader.VectorArrayParameters, p_P => p_P.ParameterName, s_Takes.Vectors));
            s_Dropped.AddRange(Drop(s_Shader.BoolParameters, p_P => p_P.ParameterName, s_Takes.Bools));
        }

        return s_Dropped;
    }

    /// <summary>The mesh materials and material variations of the partition that set their shader inline.</summary>
    private static IEnumerable<(DataContainerBase Container, ISurfaceShaderInstanceDataStruct Shader)> InlineMaterials(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.OfType<IMeshMaterial>().Select(p_M => ((DataContainerBase)p_M, p_M.Shader))
            .Concat(p_Partition.Instances.OfType<IMeshMaterialVariation>().Select(p_V => ((DataContainerBase)p_V, p_V.Shader)))
            .Where(p_M => !p_M.Item2.Shader.IsNull());

    private static InstanceRef Ref(ICtrRef<object> p_Ref) =>
        new(p_Ref.PartitionGuid, PartitionConversion.InstanceGuid(p_Ref.PartitionGuid, p_Ref.InstanceId));

    private static ShaderParameters Parameters(ISurfaceShaderInstanceDataStruct p_Shader) => ShaderParameters.Of(
        p_Shader.TextureParameters.Select(p_P => p_P.ParameterName),
        p_Shader.VectorParameters.Select(p_P => p_P.ParameterName).Concat(p_Shader.VectorArrayParameters.Select(p_P => p_P.ParameterName)),
        p_Shader.BoolParameters.Select(p_P => p_P.ParameterName));

    /// <summary>Removes the parameters whose name is not in <paramref name="p_Takes"/> and returns their names.</summary>
    private static IEnumerable<string> Drop<T>(IList<T> p_Parameters, Func<T, string> p_Name, IReadOnlySet<string> p_Takes)
    {
        var s_Dropped = p_Parameters.Where(p_P => !p_Takes.Contains(p_Name(p_P))).ToList();
        p_Parameters.RemoveAll(s_Dropped.Contains);
        return s_Dropped.Select(p_Name);
    }
}
