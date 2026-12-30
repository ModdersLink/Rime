using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Utils;

namespace RimeLib.Frostbite;

/// <summary>
/// A game Rime can have the types of, as its json in External/GameTypes describes it. TypeGenerator writes one for each game to
/// RimeLib.Serialization.Types, so that a game is known without loading its types.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class GameInfo(string p_Name, string p_Title, EngineType p_Engine, params string[] p_Executables) : Attribute
{
    private static readonly Lazy<IReadOnlyList<GameInfo>> s_All = new(() =>
        AssemblyUtils.TryLoadBindingAssembly("Types", out var s_Types) ? s_Types.GetCustomAttributes<GameInfo>().ToList() : []);

    public static IReadOnlyList<GameInfo> All => s_All.Value;

    /// <summary>The codename, which the game's types are named after.</summary>
    public string Name { get; } = p_Name;

    public string Title { get; } = p_Title;

    public EngineType Engine { get; } = p_Engine;

    /// <summary>The executables a Windows install has; none for a game that was only released on consoles.</summary>
    public IReadOnlyList<string> Executables { get; } = p_Executables;

    public string? Version { get; set; }

    public string? BuildDate { get; set; }

    /// <summary>The build the game's types are from.</summary>
    public GameBuild Build => new(Version, BuildDate);

    /// <summary>Whether the game's types are in this copy of Rime, which can have been built without them.</summary>
    public bool HasTypes => AssemblyUtils.TryLoadBindingAssembly(Name, out _);

    /// <summary>What to tell the user where <see cref="HasTypes"/> is false.</summary>
    public string MissingTypes => $"This is {Title}, but its types (RimeLib.Serialization.{Name}.dll) are not in this copy of Rime.";

    /// <summary>The game with this codename or title, in any case.</summary>
    public static GameInfo? Find(string p_Name) =>
        All.FirstOrDefault(p_Game => p_Game.Name.Equals(p_Name, StringComparison.OrdinalIgnoreCase) || p_Game.Title.Equals(p_Name, StringComparison.OrdinalIgnoreCase));

    /// <summary>The game installed in a folder by its executable, or none where no known one is there or the folder can't be read.</summary>
    public static GameInfo? In(string p_Path) => All.FirstOrDefault(p_Game => p_Game.ExecutableIn(p_Path) != null);

    /// <summary>The path of the game's executable in a folder, or none where it isn't there or the folder can't be read.</summary>
    public string? ExecutableIn(string p_Path)
    {
        try
        {
            var s_Files = Directory.Exists(p_Path) ? Directory.GetFiles(p_Path) : [];
            return Executables.Select(p_Name => s_Files.FirstOrDefault(p_F => Path.GetFileName(p_F).Equals(p_Name, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(p_F => p_F != null);
        }
        catch (Exception s_Error) when (s_Error is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public override string ToString() => $"{Title} ({Name})";
}
