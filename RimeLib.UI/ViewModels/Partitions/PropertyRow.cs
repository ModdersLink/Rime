using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using RimeLib.Editor.Documents;

namespace RimeLib.UI.ViewModels.Partitions;

/// <summary>How a row's value is edited in place.</summary>
public enum PropertyEditor
{
    None,
    Text,
    Number,
    Bool,
    Enum,
}

/// <summary>
/// One visible line of the property grid: a category heading, or a field (<see cref="Node"/>). Value
/// fields (text, numbers, booleans, enums) are edited in place; each commit is one command on the game's
/// history, made by the grid (<see cref="PropertyGridViewModel"/>).
/// </summary>
public sealed partial class PropertyRow : ObservableObject
{
    private readonly Action<PropertyRow, object?>? m_Commit;
    private bool m_Loading;

    public PropertyRow(PropertyNode? p_Node, string p_Label, string p_Value, int p_Depth, Action<PropertyRow, object?>? p_Commit = null, bool p_IsElement = false)
    {
        Node = p_Node;
        Label = p_Label;
        Value = p_Value;
        Depth = p_Depth;
        m_Commit = p_Commit;
        IsElement = p_IsElement;
        Editor = p_Commit is null ? PropertyEditor.None : EditorFor(p_Node);
        if (Editor == PropertyEditor.Enum)
            EnumOptions = Enum.GetValues(Nullable.GetUnderlyingType(p_Node!.Type) ?? p_Node.Type);
        Load();
    }

    /// <summary>The field; none for a category heading.</summary>
    public PropertyNode? Node { get; }

    public string Label { get; }

    [ObservableProperty]
    public partial string Value { get; set; }

    public int Depth { get; }

    public double Indent => Depth * 14;

    public bool IsCategory => Node is null;

    public bool IsExpandable => Node?.HasChildren == true;

    public bool IsReference => Node?.Kind == PropertyNodeKind.Reference;

    /// <summary>An element of a list (offers insert, remove and move).</summary>
    public bool IsElement { get; }

    /// <summary>A list (offers adding an element).</summary>
    public bool IsList => Node is { Kind: PropertyNodeKind.Array, Value: IList { IsFixedSize: false } };

    public string? TypeName => Node?.TypeName;

    /// <summary>The field path, for the tooltip.</summary>
    public string? Path => Node?.Path;

    [ObservableProperty]
    public partial bool IsExpanded { get; set; }

    public PropertyEditor Editor { get; }

    public bool IsTextEditor => Editor is PropertyEditor.Text or PropertyEditor.Number;

    public bool IsBoolEditor => Editor == PropertyEditor.Bool;

    public bool IsEnumEditor => Editor == PropertyEditor.Enum;

    public bool IsReadOnlyValue => !IsReference && Editor == PropertyEditor.None;

    public IEnumerable? EnumOptions { get; }

    /// <summary>The text being typed; committed with <see cref="CommitText"/>.</summary>
    [ObservableProperty]
    public partial string EditText { get; set; } = "";

    [ObservableProperty]
    public partial bool BoolValue { get; set; }

    [ObservableProperty]
    public partial object? EnumValue { get; set; }

    /// <summary>Why the typed text was refused, shown under the row.</summary>
    [ObservableProperty]
    public partial string? Error { get; set; }

    /// <summary>Reads the value from the object again (after an edit, undo or redo).</summary>
    public void Load()
    {
        if (Node is null)
            return;

        m_Loading = true;
        var s_Value = Node.Value;
        if (Node.Kind is PropertyNodeKind.Value or PropertyNodeKind.Array or PropertyNodeKind.Struct)
            Value = Node.DisplayValue;
        EditText = s_Value switch
        {
            null => "",
            string s_String => s_String,
            IFormattable s_Number => s_Number.ToString(s_Number is float or double ? "R" : null, CultureInfo.InvariantCulture),
            _ => s_Value.ToString() ?? "",
        };
        BoolValue = s_Value is true;
        EnumValue = Editor == PropertyEditor.Enum ? s_Value : null;
        Error = null;
        m_Loading = false;
    }

    /// <summary>Commits the typed text (Enter, or leaving the field). Bad text is refused and reported.</summary>
    public void CommitText()
    {
        if (Node is null || !IsTextEditor)
            return;

        if (Editor == PropertyEditor.Text)
        {
            m_Commit?.Invoke(this, EditText);
            return;
        }

        var s_Type = Nullable.GetUnderlyingType(Node.Type) ?? Node.Type;
        try
        {
            var s_Value = Convert.ChangeType(EditText.Trim(), s_Type, CultureInfo.InvariantCulture);
            Error = null;
            m_Commit?.Invoke(this, s_Value);
        }
        catch (Exception s_Ex) when (s_Ex is FormatException or OverflowException or InvalidCastException)
        {
            Error = $"Not a {s_Type.Name}: {EditText}";
        }
    }

    /// <summary>Puts back the value (Escape).</summary>
    public void Revert() => Load();

    partial void OnBoolValueChanged(bool value)
    {
        if (!m_Loading && Editor == PropertyEditor.Bool)
            m_Commit?.Invoke(this, value);
    }

    partial void OnEnumValueChanged(object? value)
    {
        if (!m_Loading && Editor == PropertyEditor.Enum && value is not null)
            m_Commit?.Invoke(this, value);
    }

    private static PropertyEditor EditorFor(PropertyNode? p_Node)
    {
        if (p_Node is not { Kind: PropertyNodeKind.Value })
            return PropertyEditor.None;

        var s_Type = Nullable.GetUnderlyingType(p_Node.Type) ?? p_Node.Type;
        if (s_Type == typeof(string))
            return PropertyEditor.Text;
        if (s_Type == typeof(bool))
            return PropertyEditor.Bool;
        if (s_Type.IsEnum)
            return PropertyEditor.Enum;
        return Type.GetTypeCode(s_Type) switch
        {
            TypeCode.SByte or TypeCode.Byte or TypeCode.Int16 or TypeCode.UInt16 or TypeCode.Int32 or TypeCode.UInt32
                or TypeCode.Int64 or TypeCode.UInt64 or TypeCode.Single or TypeCode.Double => PropertyEditor.Number,
            _ => PropertyEditor.None,
        };
    }
}
