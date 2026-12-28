namespace RimeLib.Content.Frostbite2021_1.Frostbite.Sb;

/// <summary>A superbundle and its tocs: its own, then those of the install chunks it is split over.</summary>
internal sealed class SuperbundleEntry
{
    private readonly Lazy<SuperbundleLayout[]> m_Layouts;

    public string OriginalName { get; }
    public string Name { get; }
    public bool Mounted { get; set; }

    public SuperbundleEntry(string p_Name, IReadOnlyList<string> p_TocPaths)
    {
        OriginalName = p_Name;
        Name = p_Name.ToLowerInvariant();
        m_Layouts = new Lazy<SuperbundleLayout[]>(() => p_TocPaths.AsParallel().AsOrdered().Select(p_Path => new SuperbundleLayout(p_Path)).ToArray());
    }

    /// <summary>Read when first asked for: the game has hundreds of tocs.</summary>
    public IReadOnlyList<SuperbundleLayout> Layouts => m_Layouts.Value;

    public IEnumerable<BundleInfo> Bundles => Layouts.SelectMany(p_Layout => p_Layout.Bundles);
}
