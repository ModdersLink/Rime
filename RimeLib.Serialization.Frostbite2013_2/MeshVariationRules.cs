using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>Frostbite 2013.2 mesh variation databases: entries and redirects are structs inside the database.</summary>
public class MeshVariationRules : Frostbite2_0.MeshVariationRules
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public override bool PlainEntryWithVariations => true;

    // Retail sub-worlds without meshes (gameplay, all_gamemodes_except_dm) have no database.
    public override bool OmitsEmptyDatabase => true;

    // Unlike Frostbite 2, the databases bind particle emitters' meshes too.
    public override bool UsesMeshesUnvaried(DataContainerBase p_Instance) => false;

    public override object? CreatePlainEntry(DataContainerBase p_Mesh)
    {
        if (p_Mesh is not IMeshAsset s_Mesh || p_Mesh.Partition == null)
            return null;

        return s_Types.Create<IMeshVariationDatabaseEntry>(p_New =>
        {
            p_New.Mesh = new SharedRef<IMeshAsset>(p_Mesh.Partition.PartitionGuid, p_Mesh.InstanceId);
            foreach (var s_Ref in s_Mesh.Materials)
                p_New.Materials.Add(s_Types.Create<IMeshVariationDatabaseMaterial>(p_Material =>
                {
                    p_Material.Material = s_Ref;
                    if (p_Mesh.Partition.FindInstance(s_Ref.InstanceId) is IMeshMaterial s_Own)
                        p_Material.TextureParameters.AddRange(s_Own.Shader.TextureParameters);
                }));
        });
    }

    protected override CtrRefBase GetPlacedMesh(IStaticModelGroupMemberData p_Member) => (CtrRefBase)p_Member.MeshAsset;

    protected override IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> Entries(DatabasePartitionBase p_Partition, IMeshVariationDatabase p_Database) =>
        List(p_Database).Where(p_E => p_E != null).Select(p_E => ((CtrRefBase)p_E.Mesh, p_E.VariationAssetNameHash, (object)p_E));

    protected override IEnumerable<(CtrRefBase Mesh, uint VariationHash, object Entry)> Redirects(DatabasePartitionBase p_Partition, IMeshVariationDatabase p_Database) =>
        RedirectList(p_Database).Where(p_E => p_E != null).Select(p_E => ((CtrRefBase)p_E.Mesh, p_E.VariationAssetNameHash, (object)p_E));

    public override void SetEntries(DatabasePartitionBase p_Database, IReadOnlyList<object> p_Entries)
    {
        var s_Database = (IMeshVariationDatabase)p_Database.PrimaryInstance;
        List(s_Database).Clear();
        RedirectList(s_Database).Clear();
        AddEntries(p_Database, p_Entries, []);
    }

    public override void AddEntries(DatabasePartitionBase p_Database, IReadOnlyList<object> p_Entries, IReadOnlyList<object> p_Redirects)
    {
        var s_Database = (IMeshVariationDatabase)p_Database.PrimaryInstance;
        var (s_Entries, s_Redirects) = (List(s_Database), RedirectList(s_Database));

        foreach (var s_Entry in p_Entries.Cast<IMeshVariationDatabaseEntry>())
            s_Entries.Add(s_Entry);
        foreach (var s_Entry in p_Redirects.Cast<IMeshVariationDatabaseRedirectEntry>())
            s_Redirects.Add(s_Entry);
    }

    /// <summary>The database's entries, as this engine has them.</summary>
    internal static IList<IMeshVariationDatabaseEntry> List(IMeshVariationDatabase p_Database) =>
        p_Database.Entries is IList<IMeshVariationDatabaseEntry> s_Entries ? s_Entries : throw new System.ArgumentException("A mesh variation database of another engine.", nameof(p_Database));

    private static IList<IMeshVariationDatabaseRedirectEntry> RedirectList(IMeshVariationDatabase p_Database) =>
        p_Database.RedirectEntries is IList<IMeshVariationDatabaseRedirectEntry> s_Entries ? s_Entries : throw new System.ArgumentException("A mesh variation database of another engine.", nameof(p_Database));
}
