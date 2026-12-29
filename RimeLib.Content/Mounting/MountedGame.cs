using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimeLib.Frostbite;
using RimeLib.Utils;

namespace RimeLib.Content.Mounting;

/// <summary>What depends on the mounted game and not only on its engine.</summary>
public static class MountedGame
{
    private static readonly ConditionalWeakTable<IEngineMounter, string> s_Named = new();
    private static readonly ConditionalWeakTable<IEngineMounter, Tuple<Assembly?>> s_Types = new();

    /// <summary>Says which game a mounter mounts, by its codename, in place of finding out by its executable.</summary>
    public static void SetGame(this IEngineMounter p_Mounter, string p_Game)
    {
        s_Named.AddOrUpdate(p_Mounter, p_Game);
        s_Types.Remove(p_Mounter);
    }

    /// <summary>The codename of the mounted game, or none where it was not named and its executable is not known.</summary>
    public static string? GetGame(this IEngineMounter p_Mounter) => s_Named.TryGetValue(p_Mounter, out var s_Name) ? s_Name
        : KnownGame.In(p_Mounter.GetGamePath()) is { } s_Game && s_Game.Engine == p_Mounter.GetEngineType() ? s_Game.Name
        : null;

    /// <summary>The generated types of the mounted game, or none where <see cref="GetGame"/> does not know it.</summary>
    public static Assembly? GetGameTypes(this IEngineMounter p_Mounter) => s_Types.GetValue(p_Mounter, p_M => Tuple.Create(p_M.GetGame() switch
    {
        null => null,
        var s_Game => AssemblyUtils.TryLoadBindingAssembly(s_Game, out var s_Assembly) ? s_Assembly
            : throw new NotSupportedException($"RimeLib.Serialization.{s_Game}, the types of the game in '{p_M.GetGamePath()}', could not be loaded."),
    })).Item1;

    /// <summary>What to tell the user where the mounted game is another build than its types were made from, or none.</summary>
    public static string? GetBuildWarning(this IEngineMounter p_Mounter)
    {
        if (p_Mounter.GetGame() is not { } s_Name || KnownGame.Find(s_Name) is not { } s_Game || p_Mounter.GetGameTypes() is not { } s_Types)
            return null;

        var s_Known = GameBuild.Of(s_Types);
        return GameBuild.Of(p_Mounter.GetGamePath(), s_Game) is { } s_Installed && !s_Installed.Matches(s_Known)
            ? $"This is {s_Installed}, but Rime's types of {s_Game.Title} are from {s_Known}. Most should still fit, but types that changed in between can be read wrong."
            : null;
    }

    /// <summary>An interface of the mounted game's engine, with the game's types where it uses them.</summary>
    public static T Create<T>(this IEngineMounter p_Mounter) where T : IEngineInterface
    {
        var s_New = EngineInterfaceRegistry.Create<T>(p_Mounter.GetEngineType());
        if (s_New is IGameInterface s_Interface && p_Mounter.GetGameTypes() is { } s_Game)
            s_Interface.UseGame(s_Game);
        return s_New;
    }
}
