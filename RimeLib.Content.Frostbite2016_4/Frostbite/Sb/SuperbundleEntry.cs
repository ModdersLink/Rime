namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>A superbundle and its layouts: its own, then those of the install packages it is split over.</summary>
internal sealed class SuperbundleEntry(string p_Name, IReadOnlyList<Func<SuperbundleLayout>> p_Layouts)
{
    private readonly Lazy<SuperbundleLayout[]> m_Layouts = new(() => p_Layouts.AsParallel().AsOrdered().Select(p_Read => p_Read()).ToArray());

    public string OriginalName { get; } = p_Name;
    public string Name { get; } = p_Name.ToLowerInvariant();
    public bool Mounted { get; set; }

    /// <summary>Read when first asked for: a game can have hundreds of tocs.</summary>
    public IReadOnlyList<SuperbundleLayout> Layouts => m_Layouts.Value;

    public IEnumerable<BundleInfo> Bundles => Layouts.SelectMany(p_Layout => p_Layout.Bundles);
}
