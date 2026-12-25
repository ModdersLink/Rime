using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Serialization;
using RimeLib.Toolkit;

namespace RimeLib.Cmd.Commands.Game;

[CommandDescription("Writes the geometry, material colours, lamps and breakable walls of a level for the light baker, as LEVEL.scene and as LEVEL-MODE.scene for each game mode that adds objects.")]
public class ExportLightSceneCommand : Command
{
    [CommandArgument(Description = "The path to the level partition")]
    public string LevelPartition { get; set; } = string.Empty;

    [CommandArgument(Description = "The output folder")]
    public DirectoryInfo? Destination { get; set; }

    [CommandArgument(Description = "The level of detail, 0 is the finest", Optional = true)]
    public int Lod { get; set; } = 1;

    public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
    {
        var s_Mounter = ((GameContext)p_Context).GetMounter();

        // The large levels of the textures are in them
        foreach (var s_Chunks in s_Mounter.GetAvailableSuperbundles().Where(p_Name => p_Name.Contains("chunks", StringComparison.OrdinalIgnoreCase)).Except(s_Mounter.GetMountedSuperbundles(), StringComparer.OrdinalIgnoreCase).ToList())
            s_Mounter.MountSuperbundle(s_Chunks, true).GetAwaiter().GetResult();

        Destination!.Create();
        var s_Toolkit = EngineInterfaceRegistry.Create<IToolKit>(s_Mounter.GetEngineType());

        return s_Toolkit.Initialize(s_Mounter, p_Writer) && s_Toolkit.ExportLightScene(LevelPartition, Destination.FullName, Lod);
    }
}
