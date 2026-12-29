using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RimeLib.Frostbite;

/// <summary>A game Rime has the types of, under its codename, with its engine and the executables a Windows install has.</summary>
public sealed record KnownGame(string Name, string Title, EngineType Engine, params string[] Executables)
{
    public static IReadOnlyList<KnownGame> All { get; } =
    [
        new("Venice", "Battlefield 3", EngineType.Frostbite2_0, "bf3.exe"),
        new("NFS12", "Need for Speed: The Run", EngineType.Frostbite2_0, "Need For Speed The Run.exe"),
        new("CNC", "Command & Conquer: Generals 2", EngineType.Frostbite2_0, "CnC.exe"),
        // Only released on consoles.
        new("AO4", "Army of Two: The Devil's Cartel", EngineType.Frostbite2_0),
        new("Warsaw", "Battlefield 4", EngineType.Frostbite2013_2, "bf4.exe", "bf4_x86.exe"),
        new("Havana", "Battlefield Hardline", EngineType.Frostbite2013_2, "bfh.exe"),
        new("Jupiter", "Need for Speed: Rivals", EngineType.Frostbite2013_2, "NFS14.exe", "NFS14_x86.exe"),
        new("PVZGW1", "Plants vs. Zombies: Garden Warfare", EngineType.Frostbite2013_2, "PVZ.Main_Win64_Retail.exe"),
    ];

    /// <summary>The game with this codename or title, in any case.</summary>
    public static KnownGame? Find(string p_Name) =>
        All.FirstOrDefault(p_Game => p_Game.Name.Equals(p_Name, StringComparison.OrdinalIgnoreCase) || p_Game.Title.Equals(p_Name, StringComparison.OrdinalIgnoreCase));

    /// <summary>The game installed in a folder by its executable, or none where no known one is there.</summary>
    public static KnownGame? In(string p_Path)
    {
        if (!Directory.Exists(p_Path))
            return null;

        var s_Files = Directory.EnumerateFiles(p_Path).Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return All.FirstOrDefault(p_Game => p_Game.Executables.Any(s_Files.Contains));
    }

    public override string ToString() => $"{Title} ({Name})";
}
