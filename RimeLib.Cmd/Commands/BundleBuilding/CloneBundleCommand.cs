using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using Newtonsoft.Json;
using RimeLib.Content.Mounting;
using System.Collections.Generic;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    [CommandDescription("Clones an existing bundle and lets you modify it.")]
    public class CloneBundleCommand : Command
    {
        [CommandArgument(Description = "The name of the bundle.")]
        public string? Bundle { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game the bundle is in.", Optional = true)]
        public int Id { get; set; } = 1;

        [CommandArgument(Description = "Also copy the bundle's dbx entries (the editor's text form of the EBX, which the engine " +
            "never fetches). Default false: a bundle built to be loaded does not need them.", Optional = true)]
        public bool Dbx { get; set; } = false;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_BaseContext = (BaseContext)p_Context.Parent!.Parent!;
            if (!(s_BaseContext).TryGetMounterById(Id, out var s_Mounter))
            {
                p_Writer.WriteLine($"Could not find a mounted game with the specified id '{Id}'. Use the 'list_games' command to see a list of currently mounted games.");
                return false;
            }

            var s_Problems = new List<string>();
            var s_Complete = RimeLib.Toolkit.Building.BundleCloner.CloneInto(s_Mounter!, Bundle!, ((BundleBuildingContext)p_Context).Builder, s_Problems, p_IncludeDbx: Dbx);
            foreach (var s_Problem in s_Problems)
                p_Writer.WriteLine(s_Problem);
            if (!s_Complete)
                return false;

            return true;
        }
    }
}
