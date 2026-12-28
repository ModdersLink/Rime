using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Newtonsoft.Json;
using RimeLib.Frostbite;
using Rime.Serialization.Types;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Mesh variation databases. In Frostbite 2 entries and redirects are instances of the database partition; engines that
/// keep them otherwise override how they are read and set.
/// </summary>
public class MeshVariationRules : IMeshVariationRules
{
    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> ReadEntries(DatabasePartitionBase p_Partition) =>
        p_Partition.PrimaryInstance is IMeshVariationDatabase s_Database ? Entries(p_Partition, s_Database) : [];

    public IEnumerable<(CtrRefBase Mesh, uint VariationHash)> ReadRedirects(DatabasePartitionBase p_Partition) =>
        ReadRedirectEntries(p_Partition).Select(p_E => (p_E.Mesh, p_E.VariationHash));

    public IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> ReadRedirectEntries(DatabasePartitionBase p_Partition) =>
        p_Partition.PrimaryInstance is IMeshVariationDatabase s_Database ? Redirects(p_Partition, s_Database) : [];

    /// <summary>The entries of this engine's databases, which refer to them; other engines keep them in the database.</summary>
    internal static IList<ICtrRef<IMeshVariationDatabaseEntry>> References(IMeshVariationDatabase.EntriesUnion p_Entries) =>
        p_Entries is IList<ICtrRef<IMeshVariationDatabaseEntry>> s_References ? s_References
            : throw new NotSupportedException("The mesh variation database does not refer to its entries.");

    /// <inheritdoc cref="References(IMeshVariationDatabase.EntriesUnion)"/>
    internal static IList<ICtrRef<IMeshVariationDatabaseEntry>> References(IMeshVariationDatabase.RedirectEntriesUnion p_Entries) =>
        p_Entries is IList<ICtrRef<IMeshVariationDatabaseEntry>> s_References ? s_References
            : throw new NotSupportedException("The mesh variation database does not refer to its redirect entries.");

    protected virtual IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> Entries(DatabasePartitionBase p_Partition, IMeshVariationDatabase p_Database) =>
        Entries(p_Partition, References(p_Database.Entries));

    protected virtual IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> Redirects(DatabasePartitionBase p_Partition, IMeshVariationDatabase p_Database) =>
        Entries(p_Partition, References(p_Database.RedirectEntries));

    public virtual bool PlainEntryWithVariations => false;

    public bool IsMesh(DataContainerBase p_Instance) => p_Instance is IMeshAsset;

    public IEnumerable<CtrRefBase> GetTextures(object p_Entry) =>
        ((IMeshVariationDatabaseEntry)p_Entry).Materials.SelectMany(p_M => p_M.TextureParameters)
            .Where(p_P => p_P?.Value != null && !p_P.Value.IsNull()).Select(p_P => (CtrRefBase)p_P.Value);

    public IReadOnlyList<MeshVariationMaterial> GetMaterials(object p_Entry) =>
        ((IMeshVariationDatabaseEntry)p_Entry).Materials.Select(p_M => new MeshVariationMaterial((CtrRefBase)p_M.Material, (CtrRefBase)p_M.MaterialVariation, Textures(p_M.TextureParameters))).ToList();

    public ShaderInstanceModel? GetShaderInstance(DataContainerBase p_Instance)
    {
        var s_Shader = p_Instance switch
        {
            IMeshMaterial s_Material => s_Material.Shader,
            IMeshMaterialVariation s_Variation => s_Variation.Shader,
            _ => null,
        };

        if (s_Shader == null)
            return null;

        return new ShaderInstanceModel((CtrRefBase)s_Shader.Shader, Textures(s_Shader.TextureParameters),
            s_Shader.VectorParameters.Where(p_P => p_P != null).Select(p_P => (p_P.ParameterName, new Vector4(p_P.Value.x, p_P.Value.y, p_P.Value.z, p_P.Value.w))).ToList());
    }

    private static List<(string Name, CtrRefBase Texture)> Textures(IEnumerable<ITextureShaderParameter> p_Parameters) =>
        p_Parameters.Where(p_P => p_P?.Value != null).Select(p_P => (p_P.ParameterName, (CtrRefBase)p_P.Value)).ToList();

    public virtual void SetEntries(DatabasePartitionBase p_Database, IReadOnlyList<object> p_Entries)
    {
        var s_Partition = (Ebx.DatabasePartition)p_Database;
        var s_Database = (IMeshVariationDatabase)s_Partition.PrimaryInstance;

        foreach (var s_Key in s_Partition.InstanceMap.Keys.Where(p_K => p_K != s_Partition.PrimaryInstance.InstanceId).ToList())
            s_Partition.InstanceMap.Remove(s_Key);

        var s_Entries = References(s_Database.Entries);
        s_Entries.Clear();
        References(s_Database.RedirectEntries).Clear();
        foreach (var s_Entry in p_Entries.Cast<DataContainerBase>())
        {
            if (s_Entry.InstanceId is not DataContainerId.Guid || !s_Partition.AddInstance(s_Entry))
                continue;
            s_Entries.Add(new SharedRef<IMeshVariationDatabaseEntry>(s_Partition.PartitionGuid, s_Entry.InstanceId));
        }
    }

    public virtual void AddEntries(DatabasePartitionBase p_Database, IReadOnlyList<object> p_Entries, IReadOnlyList<object> p_Redirects)
    {
        var s_Partition = (Ebx.DatabasePartition)p_Database;
        var s_Database = (IMeshVariationDatabase)s_Partition.PrimaryInstance;
        Add(p_Entries, References(s_Database.Entries));
        Add(p_Redirects, References(s_Database.RedirectEntries));

        void Add(IReadOnlyList<object> p_Added, IList<ICtrRef<IMeshVariationDatabaseEntry>> p_List)
        {
            foreach (var s_Entry in p_Added.Cast<DataContainerBase>())
            {
                if (s_Entry.InstanceId is DataContainerId.Guid && s_Partition.AddInstance(s_Entry))
                    p_List.Add(new SharedRef<IMeshVariationDatabaseEntry>(s_Partition.PartitionGuid, s_Entry.InstanceId));
            }
        }
    }

    public virtual bool OmitsEmptyDatabase => false;

    public virtual bool UsesMeshesUnvaried(DataContainerBase p_Instance) => p_Instance is IEmitterTemplateData;

    public IEnumerable<(CtrRefBase Placed, uint VariationHash)> GetPlacements(DataContainerBase p_Instance, System.Func<CtrRefBase, DataContainerBase?> p_Resolve)
    {
        switch (p_Instance)
        {
            case IStaticModelGroupEntityData s_Group:
                foreach (var s_Member in s_Group.MemberDatas)
                {
                    var s_Hashes = Enumerable.Range(0, (int)s_Member.InstanceCount)
                        .Select(i => i < s_Member.InstanceObjectVariation.Count ? s_Member.InstanceObjectVariation[i] : 0u).Distinct().ToList();
                    foreach (var s_Placed in new[] { GetPlacedMesh(s_Member), (CtrRefBase)s_Member.MemberType }.Where(p_R => !p_R.IsNull()))
                    foreach (var s_Hash in s_Hashes)
                        yield return (s_Placed, s_Hash);
                }
                break;

            // A reference object places its blueprint's meshes with its variation, or plainly.
            case IReferenceObjectData s_Reference when !s_Reference.Blueprint.IsNull():
                yield return ((CtrRefBase)s_Reference.Blueprint, p_Resolve((CtrRefBase)s_Reference.ObjectVariation) is IObjectVariation s_ReferenceVariation ? s_ReferenceVariation.NameHash : 0u);
                break;

            case IBlueprintAndVariationPair s_Pair when !s_Pair.BaseAsset.IsNull():
                yield return ((CtrRefBase)s_Pair.BaseAsset, p_Resolve((CtrRefBase)s_Pair.Variation) is IObjectVariation s_Variation ? s_Variation.NameHash : 0u);
                break;
        }
    }

    /// <summary>The mesh a member of a static model group places.</summary>
    protected virtual CtrRefBase GetPlacedMesh(IStaticModelGroupMemberData p_Member) => (CtrRefBase)p_Member.MeshEntityType;

    public uint? GetVariationHash(DataContainerBase p_Instance) => (p_Instance as IObjectVariation)?.NameHash;

    public string Fingerprint(object p_Entry)
    {
        var s_Entry = (IMeshVariationDatabaseEntry)p_Entry;
        return JsonConvert.SerializeObject(s_Entry.Materials.Select(p_M => new
        {
            Material = Ref((CtrRefBase)p_M.Material),
            Variation = Ref((CtrRefBase)p_M.MaterialVariation),
            Textures = p_M.TextureParameters.Select(p_T => $"{p_T.ParameterName}={Ref((CtrRefBase)p_T.Value)}"),
        }));
    }

    public IEnumerable<CtrRefBase> GetDrawnMaterials(object p_Entry) =>
        ((IMeshVariationDatabaseEntry)p_Entry).Materials.Select(p_M => p_M.MaterialVariation.IsNull() ? (CtrRefBase)p_M.Material : (CtrRefBase)p_M.MaterialVariation).Where(p_R => !p_R.IsNull());

    private static string Ref(CtrRefBase p_Ref) => p_Ref.IsNull() ? "" : $"{p_Ref.PartitionGuid}/{p_Ref.InstanceId}";

    private static IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> Entries(DatabasePartitionBase p_Partition, IEnumerable<ICtrRef<object>> p_Refs)
    {
        var s_Instances = p_Partition.Instances.Where(p_I => p_I != null).GroupBy(p_I => p_I.InstanceId).ToDictionary(p_G => p_G.Key, p_G => p_G.First());
        foreach (var s_Ref in p_Refs)
        {
            if (!s_Ref.IsNull() && s_Instances.TryGetValue(s_Ref.InstanceId, out var s_Instance) && s_Instance is IMeshVariationDatabaseEntry s_Entry)
                yield return ((CtrRefBase)s_Entry.Mesh, s_Entry.VariationAssetNameHash, s_Entry);
        }
    }
}
