using RimeLib.Modding;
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
/// Values (text, numbers, booleans, enums) are edited in place and lists can be changed; every edit is a
/// command on the game's history, and the grid follows edits, undos and redos made anywhere.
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

        Instances = ReadInstances();
        p_Document.SelectionChanged += OnDocumentSelectionChanged;
        p_Document.Changed += OnDocumentChanged;
        OnDocumentSelectionChanged(null, EventArgs.Empty);
    }

    public PartitionDocument Document { get; }

    public string PartitionName => Document.Name;

    public string GameName => Document.Session.Name;

    [ObservableProperty]
    public partial IReadOnlyList<InstanceItem> Instances { get; private set; }

    /// <summary>The last edit that couldn't be made, shown above the fields.</summary>
    [ObservableProperty]
    public partial string? EditError { get; set; }

    private List<InstanceItem> ReadInstances() =>
        Document.Instances.Select(p_I => new InstanceItem(p_I, PartitionDocument.Describe(p_I), p_I.InstanceId.ToString())).ToList();

    public BulkObservableCollection<PropertyRow> Rows { get; } = new();

    [ObservableProperty]
    public partial InstanceItem? SelectedInstance { get; set; }

    [ObservableProperty]
    public partial PropertyRow? SelectedRow { get; set; }

    /// <summary>Asks for the partition to be closed: both its tabs go, and the document is released.</summary>
    public event EventHandler? CloseRequested;

    public void Detach()
    {
        Document.SelectionChanged -= OnDocumentSelectionChanged;
        Document.Changed -= OnDocumentChanged;
    }

    // ---- Following edits ----

    private void OnDocumentChanged(object? p_Sender, RimeLib.Editor.Edits.ObjectChange p_Change)
    {
        if (p_Change.Kind is RimeLib.Editor.Edits.ObjectChangeKind.Asset or RimeLib.Editor.Edits.ObjectChangeKind.Entries)
            return;

        if (p_Change.Kind is RimeLib.Editor.Edits.ObjectChangeKind.Instances or RimeLib.Editor.Edits.ObjectChangeKind.Reset)
        {
            m_Syncing = true;
            Instances = ReadInstances();
            SelectedInstance = Instances.FirstOrDefault(p_I => ReferenceEquals(p_I.Instance, Document.SelectedInstance));
            m_Syncing = false;
            // A reset may have changed any field of the instance shown.
            if (p_Change.Kind == RimeLib.Editor.Edits.ObjectChangeKind.Reset && SelectedInstance is not null && ReferenceEquals(p_Change.Instance, SelectedInstance.Instance))
                Refresh();
            return;
        }

        if (SelectedInstance is null || !ReferenceEquals(p_Change.Instance, SelectedInstance.Instance))
            return;

        // A plain value: read the rows showing it again. Anything else (a struct or list replaced or
        // resized) changes the rows below it, so rebuild them, keeping what was expanded.
        var s_Row = Rows.FirstOrDefault(p_R => p_R.Path is not null && string.Equals(p_R.Path, p_Change.Path, StringComparison.OrdinalIgnoreCase));
        // A field inside a collapsed struct isn't shown: its ancestors' summaries are.
        if (p_Change.Kind == RimeLib.Editor.Edits.ObjectChangeKind.Value && (s_Row is null || s_Row.Node is { Kind: PropertyNodeKind.Value or PropertyNodeKind.Reference }))
        {
            foreach (var s_Other in Rows.Where(p_R => p_R.Path is not null && RimeLib.Modding.FieldPath.Overlaps(p_R.Path, p_Change.Path)))
                s_Other.Load();
            if (s_Row is { IsReference: true, Node.Value: CtrRefBase s_Ref })
                s_Row.Value = Document.Describe(s_Ref);
            return;
        }

        Refresh();
    }

    /// <summary>Builds the rows again, keeping expanded fields expanded and the selected field selected.</summary>
    private void Refresh()
    {
        var s_Expanded = Rows.Where(p_R => p_R.IsExpanded && p_R.Path is not null).Select(p_R => p_R.Path!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Selected = SelectedRow?.Path;
        ShowFields(SelectedInstance?.Instance);

        for (var i = 0; i < Rows.Count; i++)
        {
            if (Rows[i] is { IsExpandable: true, IsExpanded: false, Path: { } s_Path } s_Row && s_Expanded.Contains(s_Path))
                ToggleExpand(s_Row);
        }

        if (s_Selected is not null)
            SelectedRow = Rows.FirstOrDefault(p_R => string.Equals(p_R.Path, s_Selected, StringComparison.OrdinalIgnoreCase));
    }

    // ---- Editing ----

    private void Commit(PropertyRow p_Row, object? p_Value)
    {
        if (SelectedInstance?.Instance is not { } s_Instance || p_Row.Node is null)
            return;

        Try(() => Document.SetValue(s_Instance, p_Row.Node.Path, p_Value), p_Row);
    }

    private void Try(Action p_Edit, PropertyRow? p_Row = null)
    {
        try
        {
            p_Edit();
            EditError = null;
        }
        catch (Exception s_Ex) when (s_Ex is ArgumentException or InvalidOperationException or MissingMemberException or NotSupportedException)
        {
            EditError = s_Ex.Message;
            p_Row?.Load();
        }
    }

    /// <summary>"Objects[3]" → ("Objects", 3).</summary>
    private static (string List, int Index)? ElementOf(PropertyRow? p_Row)
    {
        if (p_Row is not { IsElement: true, Path: { } s_Path } || !s_Path.EndsWith(']'))
            return null;
        var s_Open = s_Path.LastIndexOf('[');
        return int.TryParse(s_Path.AsSpan(s_Open + 1, s_Path.Length - s_Open - 2), out var s_Index) ? (s_Path[..s_Open], s_Index) : null;
    }

    private int CountOf(string p_List) =>
        SelectedInstance is { } s_Item && RimeLib.Modding.FieldPath.Parse(p_List).Get(s_Item.Instance) is System.Collections.IList s_List ? s_List.Count : 0;

    /// <summary>Appends a new element (a default value, struct or empty reference) to a list.</summary>
    [RelayCommand]
    private void AddElement(PropertyRow? p_Row)
    {
        if (SelectedInstance?.Instance is not { } s_Instance || p_Row is not { IsList: true, Node: { } s_Node })
            return;
        Try(() => Document.InsertElement(s_Instance, s_Node.Path, CountOf(s_Node.Path),
            RimeLib.Editor.Edits.ArrayCommand.NewElement(RimeLib.Modding.FieldSlot.ElementType(s_Node.Type))));
    }

    /// <summary>Inserts a new element before this one.</summary>
    [RelayCommand]
    private void InsertElement(PropertyRow? p_Row)
    {
        if (SelectedInstance?.Instance is not { } s_Instance || ElementOf(p_Row) is not var (s_List, s_Index))
            return;
        var s_Type = RimeLib.Modding.FieldPath.Parse(s_List).Resolve(s_Instance).Get()?.GetType();
        Try(() => Document.InsertElement(s_Instance, s_List, s_Index,
            RimeLib.Editor.Edits.ArrayCommand.NewElement(RimeLib.Modding.FieldSlot.ElementType(s_Type ?? typeof(object)))));
    }

    [RelayCommand]
    private void RemoveElement(PropertyRow? p_Row)
    {
        if (SelectedInstance?.Instance is { } s_Instance && ElementOf(p_Row) is var (s_List, s_Index))
            Try(() => Document.RemoveElement(s_Instance, s_List, s_Index));
    }

    [RelayCommand]
    private void MoveElementUp(PropertyRow? p_Row)
    {
        if (SelectedInstance?.Instance is { } s_Instance && ElementOf(p_Row) is var (s_List, s_Index) && s_Index > 0)
            Try(() => Document.MoveElement(s_Instance, s_List, s_Index, s_Index - 1));
    }

    [RelayCommand]
    private void MoveElementDown(PropertyRow? p_Row)
    {
        if (SelectedInstance?.Instance is { } s_Instance && ElementOf(p_Row) is var (s_List, s_Index) && s_Index < CountOf(s_List) - 1)
            Try(() => Document.MoveElement(s_Instance, s_List, s_Index, s_Index + 1));
    }

    /// <summary>Sets a reference field (or element) to null.</summary>
    [RelayCommand]
    private void ClearReference(PropertyRow? p_Row)
    {
        if (SelectedInstance?.Instance is not { } s_Instance || p_Row?.Node is not { Kind: PropertyNodeKind.Reference } s_Node)
            return;
        Try(() => Document.SetValue(s_Instance, s_Node.Path, Activator.CreateInstance(s_Node.Value?.GetType() ?? s_Node.Type)), p_Row);
    }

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
        EditError = null;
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
        new(p_Node, p_Node.Name, p_Node.Kind == PropertyNodeKind.Reference && p_Node.Value is CtrRefBase s_Ref ? Document.Describe(s_Ref) : p_Node.DisplayValue,
            p_Depth, Commit, p_Node.Name.StartsWith('['));

    internal static string ShortName(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];
}
