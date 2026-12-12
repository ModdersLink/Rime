using CommunityToolkit.Mvvm.ComponentModel;
using RimeLib.Editor.Documents;

namespace RimeLib.UI.ViewModels.Partitions;

/// <summary>One visible line of the property grid: a category heading, or a field (<see cref="Node"/>).</summary>
public sealed partial class PropertyRow : ObservableObject
{
    public PropertyRow(PropertyNode? p_Node, string p_Label, string p_Value, int p_Depth)
    {
        Node = p_Node;
        Label = p_Label;
        Value = p_Value;
        Depth = p_Depth;
    }

    /// <summary>The field; none for a category heading.</summary>
    public PropertyNode? Node { get; }

    public string Label { get; }

    public string Value { get; }

    public int Depth { get; }

    public double Indent => Depth * 14;

    public bool IsCategory => Node is null;

    public bool IsExpandable => Node?.HasChildren == true;

    public bool IsReference => Node?.Kind == PropertyNodeKind.Reference;

    public string? TypeName => Node?.TypeName;

    /// <summary>The field path, for the tooltip.</summary>
    public string? Path => Node?.Path;

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }
}
