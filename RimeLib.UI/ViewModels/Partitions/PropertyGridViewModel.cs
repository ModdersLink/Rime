using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Documents;
using RimeLib.Serialization;
using RimeLib.UI.ViewModels.Explorer;

namespace RimeLib.UI.ViewModels.Partitions;

/// <summary>An instance of the partition, as listed at the top of the property grid.</summary>
public sealed record InstanceItem(DataContainerBase Instance, string Label, string Id);

/// <summary>
/// The property grid of one open partition: its instances, and the selected instance's fields
/// grouped by the class that declares them. Selection is the document's, shared with the node graph.
/// Read-only for now; editing comes with phase 3's commands.
/// </summary>
public sealed partial class PropertyGridViewModel : Tool
{
    private bool m_Syncing;

    public PropertyGridViewModel(PartitionDocument p_Document, string p_GameAlias)
    {
        Document = p_Document;
        Id = $"properties:{p_GameAlias}:{p_Document.Name}";
        Title = ShortName(p_Document.Name);
        CanClose = true;

        Instances = p_Document.Instances.Select(p_I => new InstanceItem(p_I, PartitionDocument.Describe(p_I), p_I.InstanceId.ToString())).ToList();
        p_Document.SelectionChanged += OnDocumentSelectionChanged;
        OnDocumentSelectionChanged(null, EventArgs.Empty);
    }

    public PartitionDocument Document { get; }

    public string PartitionName => Document.Name;

    public string GameName => Document.Session.Name;

    public IReadOnlyList<InstanceItem> Instances { get; }

    public BulkObservableCollection<PropertyRow> Rows { get; } = new();

    [ObservableProperty]
    public partial InstanceItem? SelectedInstance { get; set; }

    [ObservableProperty]
    public partial PropertyRow? SelectedRow { get; set; }

    /// <summary>Asks for the partition to be closed: both its tabs go, and the document is released.</summary>
    public event EventHandler? CloseRequested;

    public void Detach() => Document.SelectionChanged -= OnDocumentSelectionChanged;

    partial void OnSelectedInstanceChanged(InstanceItem? value)
    {
        if (!m_Syncing)
            Document.SelectedInstance = value?.Instance;
        ShowFields(value?.Instance);
    }

    private void OnDocumentSelectionChanged(object? p_Sender, EventArgs p_Args)
    {
        m_Syncing = true;
        SelectedInstance = Instances.FirstOrDefault(p_I => ReferenceEquals(p_I.Instance, Document.SelectedInstance));
        m_Syncing = false;
    }

    [RelayCommand]
    private void ToggleExpand(PropertyRow? p_Row)
    {
        if (p_Row?.Node is not { } s_Node || !p_Row.IsExpandable)
            return;

        var s_Index = Rows.IndexOf(p_Row);
        if (s_Index < 0)
            return;

        if (p_Row.IsExpanded)
        {
            p_Row.IsExpanded = false;
            var s_End = s_Index + 1;
            while (s_End < Rows.Count && Rows[s_End].Depth > p_Row.Depth)
                s_End++;
            Rows.RemoveRange(s_Index + 1, s_End - s_Index - 1);
            return;
        }

        p_Row.IsExpanded = true;
        Rows.InsertRange(s_Index + 1, s_Node.Children.Select(p_C => MakeRow(p_C, p_Row.Depth + 1)).ToList());
    }

    /// <summary>Follows a reference: selects the instance here, or opens the partition it's in.</summary>
    [RelayCommand]
    private void Follow(PropertyRow? p_Row)
    {
        if (p_Row?.Node is { Kind: PropertyNodeKind.Reference, Value: CtrRefBase s_Ref })
            Document.Follow(s_Ref);
    }

    [RelayCommand]
    private void ClosePartition() => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void ShowFields(DataContainerBase? p_Instance)
    {
        if (p_Instance is null)
        {
            Rows.ReplaceAll([]);
            return;
        }

        var s_Rows = new List<PropertyRow>();
        string? s_Category = null;
        foreach (var s_Node in PropertyNode.Of(p_Instance))
        {
            if (s_Node.Category != s_Category)
            {
                s_Category = s_Node.Category;
                s_Rows.Add(new PropertyRow(null, s_Category ?? "", "", 0));
            }

            s_Rows.Add(MakeRow(s_Node, 0));
        }

        Rows.ReplaceAll(s_Rows);
    }

    private PropertyRow MakeRow(PropertyNode p_Node, int p_Depth) =>
        new(p_Node, p_Node.Name, p_Node.Kind == PropertyNodeKind.Reference && p_Node.Value is CtrRefBase s_Ref ? Document.Describe(s_Ref) : p_Node.DisplayValue, p_Depth);

    internal static string ShortName(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];
}
