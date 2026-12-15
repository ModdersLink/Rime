using RimeLib.Modding;
using RimeLib.Editor.Assets;
using RimeLib.Serialization;

namespace RimeLib.Editor.Edits;

/// <summary>An asset of one game, as the undo history and change tracker know it.</summary>
public readonly record struct AssetKey(AssetKinds Kind, string Name)
{
    public static AssetKey Partition(string p_Name) => new(AssetKinds.Partition, p_Name);

    public bool Equals(AssetKey p_Other) => Kind == p_Other.Kind && string.Equals(Name, p_Other.Name, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode() => HashCode.Combine(Kind, StringComparer.OrdinalIgnoreCase.GetHashCode(Name));

    public override string ToString() => Name;
}

public enum ObjectChangeKind
{
    /// <summary>The value at <see cref="ObjectChange.Path"/> was replaced.</summary>
    Value,

    /// <summary>Elements were inserted into, removed from or moved within the list at <see cref="ObjectChange.Path"/>.</summary>
    Array,

    /// <summary>An instance was added to or removed from the asset (<see cref="ObjectChange.Instance"/>).</summary>
    Instances,

    /// <summary>
    /// The asset was set back to a state rebuilt from the game (a revert): instances may have come or gone, and any
    /// field of <see cref="ObjectChange.Instance"/> may have changed. Views read the instance again.
    /// </summary>
    Reset,

    /// <summary>The asset as a whole was added to or removed from the project (<see cref="ObjectChange.Instance"/> is null).</summary>
    Asset,

    /// <summary>Only the asset's saved entries changed (moved to another group), not its objects (<see cref="ObjectChange.Instance"/> is null).</summary>
    Entries,
}

/// <summary>
/// What an edit changed: an asset, the instance in it, and the field path in the instance
/// (e.g. <c>BlueprintTransform</c> or <c>Components[2].Transform.trans</c>).
/// </summary>
public sealed record ObjectChange(AssetKey Asset, DataContainerBase? Instance, string Path, ObjectChangeKind Kind = ObjectChangeKind.Value)
{
    /// <summary>Whether this change could have changed the value at <paramref name="p_Path"/> of <paramref name="p_Instance"/>.</summary>
    public bool Affects(DataContainerBase p_Instance, string p_Path) =>
        ReferenceEquals(Instance, p_Instance)
        && (Path.Length == 0 || p_Path.Length == 0 || FieldPath.Overlaps(Path, p_Path));
}

/// <summary>A change entry and the asset it belongs to.</summary>
public sealed record AssetEntry(AssetKey Asset, ChangeEntry Entry);

/// <summary>
/// One edit that can be undone. Commands change <c>fb.*</c> objects only in <see cref="Do"/> and
/// <see cref="Undo"/>, and say up front what they change (<see cref="Changes"/>), so the history can
/// count changes per asset and tell every view.
/// </summary>
public interface IUndoableCommand
{
    /// <summary>For the Edit menu: "Undo Set Name".</summary>
    string Description { get; }

    /// <summary>What it changes, the same for doing and undoing.</summary>
    IReadOnlyList<ObjectChange> Changes { get; }

    /// <summary>
    /// The change entries doing it records, per asset (the project saves these; phase 4). Worked out when the
    /// command is made, before it runs, so old values and list neighbours are as they were. After a successful
    /// <see cref="TryMerge"/> they describe the merged edit.
    /// </summary>
    IReadOnlyList<AssetEntry> Entries { get; }

    void Do();

    void Undo();

    /// <summary>
    /// Folds <paramref name="p_Next"/>, which has just been done, into this one (typing into one field,
    /// a slider drag), so both undo as one step. False when they aren't the same kind of edit.
    /// </summary>
    bool TryMerge(IUndoableCommand p_Next);
}

/// <summary>Commands run as one step (a transaction); undone in reverse order.</summary>
public sealed class CompositeCommand(string p_Description, IReadOnlyList<IUndoableCommand> p_Commands) : IUndoableCommand
{
    public string Description { get; } = p_Description;

    public IReadOnlyList<IUndoableCommand> Commands { get; } = p_Commands;

    public IReadOnlyList<ObjectChange> Changes { get; } = p_Commands.SelectMany(p_C => p_C.Changes).ToList();

    public IReadOnlyList<AssetEntry> Entries => Commands.SelectMany(p_C => p_C.Entries).ToList();

    public void Do()
    {
        foreach (var s_Command in Commands)
            s_Command.Do();
    }

    public void Undo()
    {
        for (var i = Commands.Count - 1; i >= 0; i--)
            Commands[i].Undo();
    }

    public bool TryMerge(IUndoableCommand p_Next) => false;
}
