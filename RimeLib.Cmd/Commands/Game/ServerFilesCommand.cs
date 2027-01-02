using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game;

[CommandDescription("Writes and verifies a dedicated server copy of the game in an empty directory.")]
public class ServerFilesCommand : Command
{
    [CommandArgument(Description = "The empty directory for the server copy.")]
    public DirectoryInfo? Directory { get; set; }

    [CommandArgument(Description = "Optional signatures.tsv for VU server files.", Optional = true)]
    public FileInfo? Signatures { get; set; }

    public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
    {
        if (Directory == null)
        {
            p_Writer.WriteLine("usage: server_files <directory> [signatures.tsv]");
            return false;
        }

        var s_Mounter = ((GameContext)p_Context).GetMounter();
        var s_ServerFiles = EngineInterfaceRegistry.Create<IServerFiles>(s_Mounter.GetEngineType());
        s_ServerFiles.Write(s_Mounter.GetGamePath(), Directory.FullName, Signatures?.FullName, p_Writer);
        return true;
    }
}
