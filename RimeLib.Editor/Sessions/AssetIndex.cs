using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;

namespace RimeLib.Editor.Sessions;

/// <summary>
/// What a session's game holds, read straight from its mounter: no copies of the mounter's
/// objects. The superbundle and bundle lists come from the game's tables of contents, so they are
/// complete before anything is mounted; partitions, resources and chunks appear as their bundles mount.
/// </summary>
public sealed class AssetIndex
{
    private readonly IEngineMounter m_Mounter;
    private readonly Lazy<IReadOnlyList<string>> m_Superbundles;
    private readonly Lazy<IReadOnlyDictionary<string, string>> m_SuperbundleOfBundle;

    internal AssetIndex(IEngineMounter p_Mounter)
    {
        m_Mounter = p_Mounter;
        m_Superbundles = new(() => p_Mounter.GetAvailableSuperbundles().ToArray());
        m_SuperbundleOfBundle = new(() =>
        {
            // A bundle listed by several superbundles belongs to the first, as the game loads it.
            var s_Map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var s_Superbundle in Superbundles)
            foreach (var s_Bundle in p_Mounter.GetBundlesInSuperbundle(s_Superbundle))
                s_Map.TryAdd(s_Bundle, s_Superbundle);
            return s_Map;
        });
    }

    /// <summary>Every superbundle in the game, in manifest order.</summary>
    public IReadOnlyList<string> Superbundles => m_Superbundles.Value;

    public IEnumerable<string> BundlesIn(string p_Superbundle) => m_Mounter.GetBundlesInSuperbundle(p_Superbundle);

    /// <summary>
    /// The game's name for a bundle named in data, e.g. <c>Levels/MP_001/Conquest</c> →
    /// <c>win32/levels/mp_001/conquest</c>: the same name ignoring case, or one ending with it after a
    /// platform folder. None when the game doesn't list it.
    /// </summary>
    public string? FindBundle(string p_Name)
    {
        var s_Bundles = m_SuperbundleOfBundle.Value;
        if (s_Bundles.ContainsKey(p_Name))
            return s_Bundles.Keys.First(p_B => string.Equals(p_B, p_Name, StringComparison.OrdinalIgnoreCase));

        var s_Suffix = "/" + p_Name.TrimStart('/');
        return s_Bundles.Keys.Where(p_B => p_B.EndsWith(s_Suffix, StringComparison.OrdinalIgnoreCase)).OrderBy(p_B => p_B.Length).FirstOrDefault();
    }

    /// <summary>The superbundle that holds a bundle, or none for a bundle the game doesn't list.</summary>
    public string? SuperbundleOf(string p_Bundle) => m_SuperbundleOfBundle.Value.GetValueOrDefault(p_Bundle);

    public BundleCounts CountsOf(string p_Bundle) => m_Mounter.GetBundleCounts(p_Bundle);

    public SuperbundleCounts CountsOfSuperbundle(string p_Superbundle) => m_Mounter.GetSuperbundleCounts(p_Superbundle);

    public IEnumerable<string> PartitionsIn(string p_Bundle) => m_Mounter.GetPartitionsInBundle(p_Bundle);

    public IEnumerable<(string Name, ResourceType ResourceType)> ResourcesIn(string p_Bundle) => m_Mounter.GetResourcesInBundle(p_Bundle);

    public IEnumerable<GUID> ChunksIn(string p_Bundle) => m_Mounter.GetChunksInBundle(p_Bundle);

    /// <summary>The mounted partitions: the mounter's own dictionary, live (see <see cref="IEngineMounter.GetResources"/>).</summary>
    public IReadOnlyDictionary<string, IMountedObject> Partitions => m_Mounter.GetPartitions();

    /// <summary>The mounted resources, live.</summary>
    public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> Resources => m_Mounter.GetResources();

    /// <summary>The mounted chunks, live.</summary>
    public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> Chunks => m_Mounter.GetChunks();
}
