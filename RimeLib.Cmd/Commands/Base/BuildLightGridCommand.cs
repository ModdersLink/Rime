using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Cmd.Commands.Base;

[CommandDescription("Packs the tables that the light baker made for a level into a mod, which loads them with the level.")]
public class BuildLightGridCommand : Command
{
    /// <summary>The strength that makes the baked light of a stock map as bright as the light that it was made with.</summary>
    private static readonly Dictionary<string, float> s_StockStrengths = new()
    {
        ["mp_001"] = 1.25f,
        ["mp_007"] = 1.43f,
        ["mp_011"] = 1.6f,
        ["mp_012"] = 1.39f,
        ["mp_017"] = 1.8f,
        ["xp2_palace"] = 1.13f,
    };

    [CommandArgument(Description = "The path to the level partition")]
    public string LevelPartition { get; set; } = string.Empty;

    [CommandArgument(Description = "The output folder of the light baker")]
    public DirectoryInfo? Tables { get; set; }

    [CommandArgument(Description = "The folder of the mod")]
    public DirectoryInfo? Mod { get; set; }

    [CommandArgument(Description = "A factor for the light of the sky, the sun and the lamps. NaN takes the known one of a stock map, or 1", Optional = true)]
    public float Strength { get; set; } = float.NaN;

    [CommandArgument(Description = "The name of the superbundle, lightgrid_LEVEL without one", Optional = true)]
    public string? Superbundle { get; set; }

    public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
    {
        var s_Tables = Tables!.Exists ? Tables.GetFiles("lightgrid*.bin") : [];
        if (s_Tables.Length == 0)
        {
            p_Writer.WriteLine($"No tables of the light baker in {Tables.FullName}.");
            return false;
        }

        var s_Partition = LevelPartition.ToLowerInvariant();
        var s_Level = s_Partition[(s_Partition.LastIndexOf('/') + 1)..];
        var s_Superbundle = Superbundle ?? $"lightgrid_{s_Level}";
        var s_Folder = Path.Combine(Mod!.FullName, "sb", "Win32");
        if (!p_Context.ProcessCommand($"build_sb {s_Superbundle} Frostbite2_0 \"{s_Folder}\"", p_Writer, out var s_Context))
            return false;

        // The name of a chunk file has the bytes of its id
        var s_Chunks = new DirectoryInfo(Path.Combine(Tables.FullName, "chunks")).GetFiles();
        foreach (var s_Chunk in s_Chunks)
            ((SbBuildingContext)s_Context!).AddChunk(new GUID(new Guid(Convert.FromHexString(s_Chunk.Name))), s_Chunk, null);

        if (!s_Context!.ProcessCommand($"build_bundle Win32/{s_Superbundle}/bundle", p_Writer, out s_Context))
            return false;

        // The table of a game mode is LEVEL/lightgrid/MODE
        foreach (var s_Table in s_Tables)
            ((BundleBuildingContext)s_Context!).AddResource($"{s_Partition}/{Path.GetFileNameWithoutExtension(s_Table.Name).Replace('-', '/')}", ResourceType.RawFileData, s_Table);

        if (!s_Context!.ProcessCommand("build", p_Writer, out s_Context) || !s_Context!.ProcessCommand("build", p_Writer, out _))
            return false;

        File.WriteAllText(Path.Combine(Mod.FullName, "mod.json"), $$"""
            {
              "Name": "Light of {{s_Level}}",
              "Version": "1.0.0",
              "Description": "The indirect light of {{s_Level}}.",
              "HasVeniceEXT": true,
              "HasWebUI": false,
              "Superbundles": ["Win32/{{s_Superbundle}}"],
              "Dependencies": { "veniceext": "^1.0.0" }
            }
            """);
        File.WriteAllText(Path.Combine(Mod.CreateSubdirectory("ext/Shared").FullName, "__init__.lua"), $$"""
            local level = '{{s_Partition}}'

            Events:Subscribe('Level:LoadResources', function(name)
              if name:lower() == level then
                ResourceManager:MountSuperBundle('{{s_Superbundle}}')
              end
            end)

            Hooks:Install('ResourceManager:LoadBundles', 100, function(hook, bundles, compartment)
              if compartment == ResourceCompartment.ResourceCompartment_Game and (SharedUtils:GetLevelName() or ''):lower() == level then
                table.insert(bundles, '{{s_Superbundle}}/bundle')
                hook:Pass(bundles, compartment)
              end
            end)

            """);
        var s_Strength = float.IsNaN(Strength) ? s_StockStrengths.GetValueOrDefault(s_Level, 1.0f) : Strength;
        // The game takes the strength back at the end of each level
        File.WriteAllText(Path.Combine(Mod.CreateSubdirectory("ext/Client").FullName, "__init__.lua"), FormattableString.Invariant($$"""
            Events:Subscribe('Level:Loaded', function(name)
              if name:lower() == '{{s_Partition}}' then
                LightGrid:SetStrength({{s_Strength}}, {{s_Strength}}, {{s_Strength}})
              end
            end)

            """));
        // For a program that puts the light into another mod
        ReportPath = Path.Combine(Mod.FullName, "light.json");
        File.WriteAllText(ReportPath, JsonSerializer.Serialize(new { level = s_Partition, superbundle = s_Superbundle, bundle = s_Superbundle + "/bundle", strength = s_Strength }));
        p_Writer.WriteLine($"Packed {s_Tables.Length} tables and {s_Chunks.Length} tiles into {Mod.FullName}, with a strength of {s_Strength.ToString(CultureInfo.InvariantCulture)}.");
        return true;
    }
}
