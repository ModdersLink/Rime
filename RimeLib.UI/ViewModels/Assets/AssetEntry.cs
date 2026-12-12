using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using RimeLib.Editor.Assets;
using RimeLib.Editor.Projects;
using RimeLib.Frostbite;

namespace RimeLib.UI.ViewModels.Assets;

/// <summary>
/// One asset in the asset browser's results. <see cref="Name"/> is the mounter's own string and
/// <see cref="Variant"/> its own object, not copies.
/// </summary>
public sealed partial class AssetEntry : ObservableObject
{
    // Reading a size may decompress the asset: at most two at a time, off the UI thread.
    private static readonly SemaphoreSlim s_SizeReads = new(2);

    private readonly SynchronizationContext m_Ui;
    private int m_SizeRequested;

    public AssetEntry(ProjectGameEntry p_Game, AssetKinds p_Kind, string p_Name, string? p_Type, IReadableObject p_Variant, int p_Bundles, SynchronizationContext p_Ui)
    {
        Game = p_Game;
        Kind = p_Kind;
        Name = p_Name;
        Type = p_Type;
        Variant = p_Variant;
        Bundles = p_Bundles;
        m_Ui = p_Ui;

        var s_Slash = p_Name.LastIndexOf('/');
        Label = s_Slash < 0 ? p_Name : p_Name[(s_Slash + 1)..];
        Folder = s_Slash < 0 ? "" : p_Name[..s_Slash];
    }

    public ProjectGameEntry Game { get; }

    public string GameName => Game.Game.Name;

    public AssetKinds Kind { get; }

    /// <summary>The full name: partition or resource path, or chunk id.</summary>
    public string Name { get; }

    /// <summary>The last part of the name.</summary>
    public string Label { get; }

    /// <summary>The path without the last part.</summary>
    public string Folder { get; }

    /// <summary>The resource type; none for partitions (until D5) and chunks.</summary>
    public string? Type { get; }

    /// <summary>The first variant, read for the size.</summary>
    public IReadableObject Variant { get; }

    /// <summary>How many bundles (or superbundles) hold a variant of it.</summary>
    public int Bundles { get; }

    public string KindName => Kind switch
    {
        AssetKinds.Partition => "Partition",
        AssetKinds.Resource => "Resource",
        AssetKinds.Chunk => "Chunk",
        _ => "",
    };

    public string Badge => Kind switch
    {
        AssetKinds.Partition => "P",
        AssetKinds.Resource => "R",
        AssetKinds.Chunk => "C",
        _ => "",
    };

    /// <summary>Highlights the tile in the thumbnail grid.</summary>
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    public string BundlesText => Bundles.ToString("N0", CultureInfo.CurrentCulture);

    /// <summary>
    /// The size in bytes, as text. Read in the background the first time it's asked for, so only
    /// rows that are shown pay for it; empty until then.
    /// </summary>
    public string? Size
    {
        get
        {
            if (Interlocked.Exchange(ref m_SizeRequested, 1) == 0)
                _ = ReadSizeAsync();
            return field;
        }
        private set => SetProperty(ref field, value);
    }

    private async Task ReadSizeAsync()
    {
        string s_Text;
        await s_SizeReads.WaitAsync().ConfigureAwait(false);
        try
        {
            s_Text = FormatSize(Variant.GetSize());
        }
        catch (Exception)
        {
            s_Text = "?";
        }
        finally
        {
            s_SizeReads.Release();
        }

        m_Ui.Post(_ => Size = s_Text, null);
    }

    public static string FormatSize(long p_Bytes) => p_Bytes switch
    {
        < 1024 => $"{p_Bytes} B",
        < 1024 * 1024 => $"{p_Bytes / 1024.0:0.#} KB",
        < 1024L * 1024 * 1024 => $"{p_Bytes / (1024.0 * 1024):0.#} MB",
        _ => $"{p_Bytes / (1024.0 * 1024 * 1024):0.##} GB",
    };

    public override string ToString() => $"{KindName} {Name}";
}

/// <summary>A line of the thumbnail grid: as many entries as fit across.</summary>
public sealed class AssetGridRow(AssetEntry[] p_Entries)
{
    public AssetEntry[] Entries { get; } = p_Entries;
}
