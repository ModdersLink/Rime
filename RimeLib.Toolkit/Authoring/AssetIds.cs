using System.Security.Cryptography;
using System.Text;
using RimeLib.Frostbite.Core;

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

    /// <summary>The bundle every output of the asset is linked into.</summary>
    public static string Bundle(string p_AssetId) => "win32/rime_" + For(p_AssetId, "model").ToString("N");
}
