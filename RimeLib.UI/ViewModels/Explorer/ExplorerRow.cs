using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RimeLib.UI.ViewModels.Explorer;

public enum ExplorerRowKind
{
    Superbundle,
    Bundle,

    /// <summary>A bundle's "Partitions", "Resources" or "Chunks" heading, or a resource type under "Resources".</summary>
    Group,

    Folder,
    Partition,
    Resource,
    Chunk,

    /// <summary>A line of text such as "Mount bundles to browse by path" or "1,234 more results".</summary>
    Message,
}

/// <summary>
/// One visible line of the explorer. Rows exist only while shown: expanding a node creates its
/// children from the mounter's lists, collapsing drops them. <see cref="Name"/> is the string the
/// mounter returned, not a copy.
/// </summary>
public sealed partial class ExplorerRow : ObservableObject
{
    public ExplorerRow(ExplorerRowKind p_Kind, string p_Name, string p_Label, int p_Depth, ExplorerRow? p_Parent, bool p_IsExpandable)
    {
        Kind = p_Kind;
        Name = p_Name;
        Label = p_Label;
        Depth = p_Depth;
        Parent = p_Parent;
        IsExpandable = p_IsExpandable;
    }

    public ExplorerRowKind Kind { get; }

    /// <summary>The full name: superbundle, bundle, partition or resource path, chunk id, folder path.</summary>
    public string Name { get; }

    /// <summary>What the row shows: the name, or its last part under a folder.</summary>
    public string Label { get; }

    public int Depth { get; }

    public ExplorerRow? Parent { get; }

    public bool IsExpandable { get; }

    /// <summary>The indentation, for the view.</summary>
    public double Indent => Depth * 14;

    /// <summary>A short badge for the kind, for the view.</summary>
    public string Badge => Kind switch
    {
        ExplorerRowKind.Superbundle => "SB",
        ExplorerRowKind.Bundle => "B",
        ExplorerRowKind.Folder => "▸",
        ExplorerRowKind.Partition => "P",
        ExplorerRowKind.Resource => "R",
        ExplorerRowKind.Chunk => "C",
        _ => "",
    };

    public bool IsSuperbundle => Kind == ExplorerRowKind.Superbundle;

    public bool IsBundle => Kind == ExplorerRowKind.Bundle;

    public bool IsMessage => Kind == ExplorerRowKind.Message;

    public bool IsPartition => Kind == ExplorerRowKind.Partition;

    public bool HasContextMenu => Kind is ExplorerRowKind.Superbundle or ExplorerRowKind.Bundle or ExplorerRowKind.Partition;

    /// <summary>What a group or resource row filters on: "partitions", "resources", "chunks", or a resource type.</summary>
    public string? Group { get; init; }

    /// <summary>The bundle a group, partition, resource or chunk row was listed under, if any.</summary>
    public string? Bundle { get; init; }

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }

    /// <summary>False dims the row: a bundle (or superbundle) not mounted yet.</summary>
    [ObservableProperty]
    public partial bool IsMounted { get; set; } = true;

    /// <summary>A mount for this row is running.</summary>
    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>Grey text on the right: counts.</summary>
    [ObservableProperty]
    public partial string? Detail { get; set; }

    public override string ToString() => $"{Kind} {Name}";
}
