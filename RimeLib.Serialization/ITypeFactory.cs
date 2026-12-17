using System;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Types;

/// <summary>
/// Creates one game's objects by interface. Rime never names a game's class: it asks the game's factory
/// (<c>session.Types.Create&lt;IMeshAsset&gt;()</c>). Generated per game.
/// </summary>
public interface ITypeFactory
{
    /// <summary>The game's internal name (<c>Warsaw</c>).</summary>
    string Game { get; }

    /// <exception cref="Exception"><c>TypeNotInGameException</c>:The game has no class for <typeparamref name="T"/>, or only an abstract one.</exception>
    T Create<T>() where T : class;

    /// <summary>A new object of the game's class for <typeparamref name="T"/>, or null when it has none.</summary>
    T? TryCreate<T>() where T : class;

    /// <summary>A new object of the game's class for the interface, or null when it has none.</summary>
    object? TryCreate(Type p_Interface);

    /// <summary>The game's class for the interface, abstract ones included, or null when it has none.</summary>
    Type? ClassOf(Type p_Interface);
}

/// <summary>Names a game types assembly's game, engine and factory, so it can be found by loading the assembly.</summary>
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class GameTypesAttribute(string p_Game, EngineType p_Engine, Type p_Factory) : Attribute
{
    public string Game { get; } = p_Game;

    /// <summary>The engine whose readers and writers the types are laid out for.</summary>
    public EngineType Engine { get; } = p_Engine;

    /// <summary>The game's <see cref="ITypeFactory"/>, with a public parameterless constructor.</summary>
    public Type Factory { get; } = p_Factory;
}
