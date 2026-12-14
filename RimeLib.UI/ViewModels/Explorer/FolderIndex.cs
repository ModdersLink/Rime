using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.UI.ViewModels.Explorer;

/// <summary>
/// Mounted partitions and resources arranged by path ("a/b/c" → folders a, a/b and item c). Holds
/// the mounter's own name strings; built in the background.
/// </summary>
public sealed class FolderIndex
{
    public FolderNode Root { get; } = new("", "");

    /// <summary>Folders below the root, at any depth.</summary>
    public int CountFolders() => Count(Root);

    private static int Count(FolderNode p_Node) => p_Node.Folders.Values.Sum(p_F => 1 + Count(p_F));

    public static FolderIndex Build(IEnumerable<string> p_Partitions, IEnumerable<string> p_Resources)
    {
        var s_Index = new FolderIndex();
        foreach (var s_Name in p_Partitions)
            s_Index.FolderOf(s_Name).Partitions.Add(s_Name);
        foreach (var s_Name in p_Resources)
            s_Index.FolderOf(s_Name).Resources.Add(s_Name);

        s_Index.Root.Sort();
        return s_Index;
    }

    private FolderNode FolderOf(string p_Name)
    {
        var s_Node = Root;
        var s_Start = 0;
        for (var s_Slash = p_Name.IndexOf('/'); s_Slash >= 0; s_Slash = p_Name.IndexOf('/', s_Start))
        {
            var s_Part = p_Name.Substring(s_Start, s_Slash - s_Start);
            if (!s_Node.Folders.TryGetValue(s_Part, out var s_Child))
                s_Node.Folders[s_Part] = s_Child = new FolderNode(p_Name[..s_Slash], s_Part);
            s_Node = s_Child;
            s_Start = s_Slash + 1;
        }

        return s_Node;
    }
}

public sealed class FolderNode(string p_Path, string p_Name)
{
    public string Path { get; } = p_Path;

    public string Name { get; } = p_Name;

    public SortedDictionary<string, FolderNode> Folders { get; } = new(StringComparer.OrdinalIgnoreCase);

    public List<string> Partitions { get; } = new();

    public List<string> Resources { get; } = new();

    internal void Sort()
    {
        Partitions.Sort(StringComparer.OrdinalIgnoreCase);
        Resources.Sort(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Folder in Folders.Values)
            s_Folder.Sort();
    }
}
