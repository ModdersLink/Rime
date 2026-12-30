using System.Security.Cryptography;
using System.Text;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Shared;

namespace RimeLib.Toolkit.Authoring;

public static class AssetIds
{
    /// <summary>
    /// The identifier of one output of an asset. Existing outputs keep their key spelling and byte order, because
    /// saved references and published bundles use these values. They were always stored through <see cref="GUID"/>,
    /// which clears the lowest bit of the last byte.
    /// </summary>
    public static Guid For(string p_AssetId, string p_Key)
    {
        var s_Hash = SHA256.HashData(Encoding.UTF8.GetBytes($"rime/{p_AssetId}/{p_Key}"));
        return new Guid(new GUID(new Guid(s_Hash.AsSpan(0, 16))).Id);
    }

    /// <summary>
    /// The identifier of an existing game object, which can have the lowest bit of its last byte set. The conversion from
    /// <see cref="Guid"/> to <see cref="GUID"/> clears that bit.
    /// </summary>
    public static GUID Reference(Guid p_Id) => new(p_Id.ToString("D"));

    public static SharedRef<T> Reference<T>(Guid p_Partition, Guid p_Instance) where T : class =>
        new(Reference(p_Partition), new DataContainerId.Guid(Reference(p_Instance)));

    public static SharedRef<T> Reference<T>(AssetReference p_Asset) where T : class => Reference<T>(p_Asset.Partition, p_Asset.Instance);

    /// <summary>The bundle every output of the asset is linked into.</summary>
    public static string Bundle(string p_AssetId) => "win32/rime_" + For(p_AssetId, "model").ToString("N");

    /// <summary>The bundle of an asset, which can have to load beside one of the game.</summary>
    public static string Bundle(AssetDocument p_Asset) => p_Asset.Beside.Count == 0
        ? Bundle(p_Asset.Id)
        : BundleBeside(p_Asset.Beside, For(p_Asset.Id, "model").ToString("N"));

    /// <summary>
    /// The name of a bundle that has to load beside a bundle of the game. It has the hash of the lowercase name without the
    /// platform of each bundle that will do, so that whoever loads it knows the place without another file.
    /// </summary>
    public static string BundleBeside(IReadOnlyList<string> p_Bundles, string p_Id) =>
        $"win32/beside_{string.Join('_', p_Bundles.Select(p_B => RimeLib.Frostbite.Utils.HashQuickLowerCase(p_B.Split('/', 2)[1]).ToString("x8")))}_{p_Id}";

    /// <summary>The bundles of a level that have something, when only game modes have it. p_Target starts with the level's own bundle.</summary>
    public static IReadOnlyList<string> Beside(IReadOnlyList<string> p_Bundles, IReadOnlyList<string> p_Target) =>
        p_Bundles.Contains(p_Target[0], StringComparer.OrdinalIgnoreCase) ? [] : p_Bundles;

    /// <summary>
    /// The bundles that have a partition, of the superbundles that p_Target, the loaded bundles of a level, has it from. Empty
    /// when none of p_Target has it.
    /// </summary>
    public static IReadOnlyList<string> BundlesWith(IMountedObject p_Partition, IReadOnlyList<string> p_Target)
    {
        var s_Levels = p_Partition.Variants.Where(p_V => p_Target.Any(p_V.IsInBundle)).Select(p_V => p_V.GetContainedSuperbundle()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return p_Partition.Variants.Where(p_V => s_Levels.Contains(p_V.GetContainedSuperbundle())).Select(p_V => p_V.GetContainedBundle()).OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal).ToList();
    }
}
