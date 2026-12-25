using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Serialization;
using RimeLib.Toolkit;

namespace RimeLib.Cmd.Commands.Game;

[CommandDescription("Writes the geometry, material colours, lamps and breakable walls of a level for the light baker, as LEVEL.scene and as LEVEL-MODE.scene for each game mode that adds objects. Mounts what the level needs.")]
public class ExportLightSceneCommand : Command
{
    [CommandArgument(Description = "The path to the level partition")]
    public string LevelPartition { get; set; } = string.Empty;

    [CommandArgument(Description = "The output folder")]
    public DirectoryInfo? Destination { get; set; }

    [CommandArgument(Description = "The level of detail, 0 is the finest", Optional = true)]
    public int Lod { get; set; } = 1;

    [CommandArgument(Description = "The folder of a playable mod of MapEditor, whose changes the scenes get", Optional = true)]
    public DirectoryInfo? Mod { get; set; }

    public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
    {
        var s_Mounter = ((GameContext)p_Context).GetMounter();
        BuiltMod? s_Mod = null;

        try
        {
            // The game takes the ground of the mod before that of the level
            if (Mod is not null)
            {
                s_Mod = new BuiltMod(Mod.FullName, LevelPartition);
                foreach (var (s_Name, s_File) in s_Mod.Superbundles)
                    s_Mounter.MountStandaloneSuperbundle(s_Name, s_File, true).GetAwaiter().GetResult();
            }

            s_Mounter.MountLevels([.. s_Mod?.OtherLevels ?? [], "Win32/" + LevelPartition]);
        }
        catch (Exception s_Error) when (s_Error is ArgumentException or IOException or InvalidDataException)
        {
            p_Writer.WriteLine(s_Error.Message);
            return false;
        }

        Destination!.Create();
        var s_Toolkit = EngineInterfaceRegistry.Create<IToolKit>(s_Mounter.GetEngineType());

        if (s_Mod is not null)
            ReportPath = Path.Combine(Destination.FullName, "notes.txt");

        return s_Toolkit.Initialize(s_Mounter, p_Writer) && s_Toolkit.ExportLightScene(LevelPartition, Destination.FullName, Lod, s_Mod);
    }
}
