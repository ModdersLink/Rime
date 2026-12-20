using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// The given blueprints whose placements the server keeps as transient bangers: the blueprint's Object is a
    /// BangerEntityData and the blueprint has no event, property or link connection at all (vehicles/ah6/ah6_wreckmain,
    /// ah6_wrecktail, xp5 ah1z_wrecktail, the delivery truck hood). A wreck that does have connections in its
    /// blueprint (growleritv_wreck, the t90, sprut and stryker wrecks) is kept static, as a level object.
    ///
    /// Observed on XP3_Shield and XP5_002 layouts: such a banger placed in a level is removed by the server
    /// TimeToLive seconds after the round starts, and every static banger the level spawns AFTER it never reaches a
    /// client that joins later (the client held the two wrecks placed ahead of the first AH6 wreck and none of the
    /// rest; without the AH6 wrecks it held all but the one placed after the hood). The game's own levels place
    /// none of these: they are the wreckage a destroyed vehicle spawns mid-round.
    /// </summary>
    [CommandDescription("Lists which of the given blueprints are transient bangers (a BangerEntityData Object, no connections), as JSON.")]
    public class FindTransientBangersCommand : Command
    {
        [CommandArgument(Description = "The blueprints, separated by ';' (names or partition GUIDs), or @file with one per line.")]
        public string? Blueprints { get; set; }

        [CommandArgument(Description = "Where to write {partition guid: {Name, TimeToLive}} of the transient ones.")]
        public FileInfo? Destination { get; set; }

        private static readonly string[] s_ConnectionFields = { "EventConnections", "PropertyConnections", "LinkConnections" };

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Blueprints) || Destination == null)
            {
                p_Writer.WriteLine("usage: find_transient_bangers <blueprint;...|@file> <destination.json>");
                return false;
            }

            var s_Mounter = ((GameContext)p_Context).GetMounter();
            var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_Mounter.GetEngineType());
            var s_Given = (Blueprints!.StartsWith('@') ? File.ReadAllLines(Blueprints[1..]) : Blueprints.Split(';'))
                .Select(p_B => p_B.Trim().ToLowerInvariant()).Where(p_B => p_B.Length > 0).Distinct().ToList();

            var s_Out = new SortedDictionary<string, Dictionary<string, object>>();
            var s_Gone = 0;
            foreach (var s_Blueprint in s_Given)
            {
                string s_Name;
                if (Guid.TryParse(s_Blueprint, out _) && s_Mounter.TryGetPartitionByGuid(new GUID(s_Blueprint), out var s_ByGuid, out _))
                    s_Name = s_ByGuid;
                else
                    s_Name = s_Blueprint;
                if (!s_Mounter.TryGetPartition(s_Name, out var s_Partition))
                {
                    p_Writer.WriteLine($"Blueprint {s_Blueprint} names no partition; left out.");
                    s_Gone++;
                    continue;
                }

                JObject s_Json;
                try
                {
                    s_Json = JObject.Parse(s_Converter.FromPartitionObject(s_Name, s_Partition.FirstVariant).ToJsonString());
                }
                catch (Exception s_Exception)
                {
                    p_Writer.WriteLine($"Blueprint {s_Blueprint} does not parse ({s_Exception.Message}); left out.");
                    s_Gone++;
                    continue;
                }

                if (Transient(s_Json) is { } s_TimeToLive)
                    s_Out[((string)s_Json["PartitionGuid"]!).ToLowerInvariant()] = new Dictionary<string, object>
                    {
                        ["Name"] = (string?)s_Json["Name"] ?? s_Name,
                        ["TimeToLive"] = s_TimeToLive,
                    };
            }

            File.WriteAllText(Destination.FullName, JsonConvert.SerializeObject(s_Out, Formatting.Indented));
            p_Writer.WriteLine($"find_transient_bangers: {s_Given.Count - s_Gone} blueprint(s), {s_Out.Count} transient -> {Destination.FullName}");
            return true;
        }

        /// <summary>The Object's TimeToLive when the partition is a transient banger blueprint, otherwise null.</summary>
        private static double? Transient(JObject p_Partition)
        {
            if (p_Partition["Instances"] is not JObject s_Instances || (string?)p_Partition["PrimaryInstanceGuid"] is not { } s_Primary ||
                s_Instances[s_Primary] is not JObject s_Blueprint)
                return null;

            if (s_Blueprint["Object"] is not JObject s_Ref || (string?)s_Ref["InstanceGuid"] is not { } s_ObjectGuid ||
                !string.Equals((string?)s_Ref["PartitionGuid"], (string?)p_Partition["PartitionGuid"], StringComparison.OrdinalIgnoreCase) ||
                s_Instances[s_ObjectGuid] is not JObject s_Object || (string?)s_Object["$type"] != "BangerEntityData")
                return null;

            if (s_ConnectionFields.Any(p_F => s_Blueprint[p_F] is JArray { Count: > 0 }))
                return null;

            return (double?)s_Object["TimeToLive"] ?? 0.0;
        }
    }
}
