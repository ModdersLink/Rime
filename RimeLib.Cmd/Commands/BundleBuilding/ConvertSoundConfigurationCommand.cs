using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// A source's sound configuration on a sound patch of the target's: the engines' patches differ, but a configuration
    /// of the target's own that plays the same kind of sound only needs the source's names, ids and assets in it.
    /// </summary>
    [CommandDescription("Adds a source game's sound patch configuration, made from one of the target's that plays another sound, such as a level's loading music.")]
    public class ConvertSoundConfigurationCommand : Command
    {
        [CommandArgument(Description = "The source's configuration, e.g. sound/levels/mp_prison/music/mp_prison_music_loading_spc.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the source.")]
        public int Id { get; set; }

        [CommandArgument(Description = "The target's configuration to take the patch from, e.g. sound/levels/mp15/music/mp15_music_loading_01_patchconfig.")]
        public string? Template { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the target.")]
        public int TemplateId { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Base = (BaseContext)s_Bundle.Parent!.Parent!;
            JObject? Read(int p_Id, string? p_Name)
            {
                if (s_Base.GetMounters().TryGetValue(p_Id, out var s_Game) && !string.IsNullOrWhiteSpace(p_Name) && s_Game.TryGetPartition(p_Name.ToLowerInvariant(), out var s_Partition))
                    return JObject.Parse(s_Base.PartitionsOf(s_Game).Reader.FromPartitionObject(p_Name.ToLowerInvariant(), s_Partition.FirstVariant).ToJsonString());

                p_Writer.WriteLine($"Game {p_Id} has no '{p_Name}'.");
                return null;
            }

            if (Read(Id, Name) is not { } s_Source || Read(TemplateId, Template) is not { } s_Template)
                return false;

            static JObject Primary(JObject p_Partition) => (JObject)p_Partition["Instances"]![(string)p_Partition["PrimaryInstanceGuid"]!]!;
            var s_Primary = Primary(s_Template);
            var s_Entries = ((JObject)s_Source["Instances"]!).Properties().Where(p_I => p_I.Value["NameHash"] != null).ToDictionary(p_I => (long)p_I.Value["NameHash"]!);
            var s_Instances = ((JObject)s_Template["Instances"]!).Properties().ToList();

            // Its entries take the values the source gives the parameters of the same name.
            foreach (var s_Entry in s_Instances.Where(p_I => p_I.Value["NameHash"] != null))
            {
                if (!s_Entries.TryGetValue((long)s_Entry.Value["NameHash"]!, out var s_Own))
                {
                    p_Writer.WriteLine($"'{Name}' has no parameter {s_Entry.Value["NameHash"]}, which '{Template}' sets.");
                    return false;
                }
                s_Entry.Value["Value"] = (s_Own.Value["Asset"] ?? s_Own.Value["Value"])!.DeepClone();
            }

            s_Primary["Name"] = Primary(s_Source)["Name"];
            s_Template["Name"] = s_Source["Name"];

            var s_Json = s_Template.ToString();
            foreach (var (s_From, s_To) in s_Instances.Where(p_I => p_I.Value["NameHash"] != null).Select(p_I => (p_I.Name, s_Entries[(long)p_I.Value["NameHash"]!].Name))
                         .Append(((string)s_Template["PartitionGuid"]!, (string)s_Source["PartitionGuid"]!))
                         .Append(((string)s_Template["PrimaryInstanceGuid"]!, (string)s_Source["PrimaryInstanceGuid"]!)))
                s_Json = s_Json.Replace(s_From, s_To, StringComparison.OrdinalIgnoreCase);

            s_Bundle.AddJsonPartition(new StringReader(s_Json), Name!.ToLowerInvariant());
            p_Writer.WriteLine($"'{Name}' plays its sound through the patch of '{Template}'.");
            return true;
        }
    }
}
