namespace RimeLib.Serialization.Types;

/// <summary>
/// Set on an interface field the game behind the object doesn't have. Reading such a field gives its
/// default; <see cref="EbxObjects.HasField"/> tells in advance.
/// </summary>
public sealed class FieldNotInGameException(string p_Game, string p_Type, string p_Field)
    : InvalidOperationException($"{p_Game}'s {p_Type} has no field {p_Field}.")
{
    public string Game { get; } = p_Game;
    public string Type { get; } = p_Type;
    public string Field { get; } = p_Field;
}

/// <summary>A shared enum member the game's enum doesn't have.</summary>
public sealed class EnumMemberNotInGameException(string p_Game, Enum p_Member)
    : InvalidOperationException($"{p_Game}'s {p_Member.GetType().Name} has no member {p_Member}.")
{
    public string Game { get; } = p_Game;
    public Enum Member { get; } = p_Member;
}

/// <summary>An interface the game has no (creatable) class for.</summary>
public sealed class TypeNotInGameException(string p_Game, Type p_Interface)
    : InvalidOperationException($"{p_Game} has no class for {p_Interface.Name}.")
{
    public string Game { get; } = p_Game;
    public Type Interface { get; } = p_Interface;
}
