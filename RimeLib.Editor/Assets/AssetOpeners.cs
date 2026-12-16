using RimeLib.Editor.Projects;

namespace RimeLib.Editor.Assets;

/// <summary>An asset to open: its game, kind, name and, for resources, its type's name.</summary>
public sealed record AssetRef(ProjectGameEntry Game, AssetKinds Kind, string Name, string? Type = null);

/// <summary>
/// A viewer for one kind of asset, optionally only for some types (e.g. a mesh viewer for
/// <c>MeshSet</c> resources). <paramref name="Open"/> shows the asset; it runs on the UI thread.
/// </summary>
/// <param name="Name">What the viewer is called, e.g. "Property Grid"; for an "Open With" menu.</param>
/// <param name="Types">The type names it opens, ignoring case; none for every type of its kind.</param>
public sealed record AssetOpener(string Name, AssetKinds Kind, IReadOnlySet<string>? Types, Func<AssetRef, Task> Open)
{
    public bool CanOpen(AssetRef p_Asset) =>
        (Kind & p_Asset.Kind) != 0 && (Types is null || (p_Asset.Type is not null && Types.Contains(p_Asset.Type)));

    /// <summary>Whether it names the asset's type, so it wins over openers for the whole kind.</summary>
    public bool IsSpecificTo(AssetRef p_Asset) => Types is not null && CanOpen(p_Asset);
}

/// <summary>
/// Which viewer opens which asset. The Game Explorer and the asset browser open assets through it,
/// and each viewer registers itself when it's added, so neither needs to know the viewers.
/// </summary>
public sealed class AssetOpenerRegistry
{
    private readonly List<AssetOpener> m_Openers = new();

    public IReadOnlyList<AssetOpener> Openers => m_Openers;

    /// <summary>Adds a viewer. Among viewers equally specific to an asset, the first registered is the default.</summary>
    public AssetOpener Register(string p_Name, AssetKinds p_Kind, IEnumerable<string>? p_Types, Func<AssetRef, Task> p_Open)
    {
        var s_Opener = new AssetOpener(p_Name, p_Kind, p_Types?.ToHashSet(StringComparer.OrdinalIgnoreCase), p_Open);
        m_Openers.Add(s_Opener);
        return s_Opener;
    }

    /// <summary>Every viewer that can open the asset: those for its type first, then those for its whole kind.</summary>
    public IReadOnlyList<AssetOpener> FindAll(AssetRef p_Asset) =>
        m_Openers.Where(p_O => p_O.CanOpen(p_Asset)).OrderBy(p_O => p_O.IsSpecificTo(p_Asset) ? 0 : 1).ToList();

    /// <summary>The default viewer for the asset; none when nothing opens it yet.</summary>
    public AssetOpener? Find(AssetRef p_Asset) => FindAll(p_Asset).FirstOrDefault();
}
