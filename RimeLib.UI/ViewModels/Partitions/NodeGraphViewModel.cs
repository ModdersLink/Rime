using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Mvvm.Controls;
using RimeLib.Editor.Documents;
using RimeLib.Serialization;

namespace RimeLib.UI.ViewModels.Partitions;

/// <summary>A connection as listed in the placeholder node graph.</summary>
public sealed record ConnectionItem(Connection Connection, string Kind, string Source, string Target, string Ports, bool InvolvesSelection);

/// <summary>
/// The node graph of one open partition. For now a placeholder: the partition's connections as a
/// list. Selection is the document's, shared with the property grid; clicking an end selects it.
/// </summary>
public sealed partial class NodeGraphViewModel : Document
{
    public NodeGraphViewModel(PartitionDocument p_Document, string p_GameAlias)
    {
        Document = p_Document;
        Id = $"nodegraph:{p_GameAlias}:{p_Document.Name}";
        Title = PropertyGridViewModel.ShortName(p_Document.Name) + " (graph)";
        CanClose = true;

        p_Document.SelectionChanged += OnDocumentSelectionChanged;
        Refresh();
    }

    public PartitionDocument Document { get; }

    public string PartitionName => Document.Name;

    public ObservableCollection<ConnectionItem> Connections { get; } = new();

    public int TotalConnections => Document.Connections.Count;

    /// <summary>Show only the connections to or from the selected instance.</summary>
    [ObservableProperty]
    public partial bool OnlySelected { get; set; } = true;

    [ObservableProperty]
    public partial string? SelectedLabel { get; set; }

    public void Detach() => Document.SelectionChanged -= OnDocumentSelectionChanged;

    partial void OnOnlySelectedChanged(bool value) => Refresh();

    private void OnDocumentSelectionChanged(object? p_Sender, EventArgs p_Args) => Refresh();

    /// <summary>Selects a connection's source (in this partition) or opens its partition.</summary>
    [RelayCommand]
    private void FollowSource(ConnectionItem? p_Item)
    {
        if (p_Item is not null)
            Document.Follow(p_Item.Connection.Source);
    }

    [RelayCommand]
    private void FollowTarget(ConnectionItem? p_Item)
    {
        if (p_Item is not null)
            Document.Follow(p_Item.Connection.Target);
    }

    private void Refresh()
    {
        var s_Selected = Document.SelectedInstance;
        SelectedLabel = s_Selected is null ? null : PartitionDocument.Describe(s_Selected);

        Connections.Clear();
        foreach (var s_Connection in Document.Connections)
        {
            var s_Involves = s_Selected is not null && (Is(s_Connection.Source, s_Selected) || Is(s_Connection.Target, s_Selected));
            if (OnlySelected && !s_Involves)
                continue;

            var s_Ports = $"{s_Connection.SourcePort ?? "?"} → {s_Connection.TargetPort ?? "?"}";
            Connections.Add(new ConnectionItem(s_Connection, s_Connection.Kind, Document.Describe(s_Connection.Source), Document.Describe(s_Connection.Target), s_Ports, s_Involves));
        }
    }

    private bool Is(CtrRefBase p_Ref, DataContainerBase p_Instance) =>
        p_Ref.PartitionGuid == Document.Partition.PartitionGuid && Equals(p_Ref.InstanceId, p_Instance.InstanceId);
}
