using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// The registry entries a sub-world needs for content it places from partitions it carries itself: each root's
    /// closure derived with the registry rules derive_registry measures against the game, united. A game sub-world
    /// lists the networked data of every blueprint it ships (XP5_002's CQL: a placed T90 wreck's PhysicsEntityData in
    /// EntityRegistry, its blueprint in BlueprintRegistry). A custom level that carried such a blueprint without
    /// listing it ran on the server, but every joining client exited 5 at deploy (XP3_Shield and XP5_002 layouts);
    /// with the same entries listed in the custom level's RegistryContainer, the client joins.
    /// </summary>
    [CommandDescription("Derives the registry entries the closures of the given roots need, and writes them as JSON.")]
    public class DeriveRootsRegistryCommand : Command
    {
        [CommandArgument(Description = "The roots, separated by ';' (names or partition GUIDs), or @file with one per line.")]
        public string? Roots { get; set; }

        [CommandArgument(Description = "Where to write the entries: {kind: [{PartitionGuid, InstanceGuid}]}.")]
        public FileInfo? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Roots) || Destination == null)
            {
                p_Writer.WriteLine("usage: derive_roots_registry <root;...|@file> <destination.json>");
                return false;
            }

            var s_Mounter = ((GameContext)p_Context).GetMounter();
            var s_Deriver = new RegistryDeriver(s_Mounter);
            var s_Roots = (Roots!.StartsWith('@') ? File.ReadAllLines(Roots[1..]) : Roots.Split(';'))
                .Select(p_R => p_R.Trim().ToLowerInvariant()).Where(p_R => p_R.Length > 0).Distinct().ToList();

            var s_Entries = new Dictionary<string, List<string>>();
            var s_Gone = 0;
            foreach (var s_Given in s_Roots)
            {
                var s_Root = Guid.TryParse(s_Given, out _) && !s_Mounter.TryGetPartition(s_Given, out _)
                    && s_Mounter.TryGetPartitionByGuid(new GUID(s_Given), out var s_ByGuid, out _) ? s_ByGuid.ToLowerInvariant() : s_Given;
                if (!s_Mounter.TryGetPartition(s_Root, out _))
                {
                    p_Writer.WriteLine($"Root {s_Given} names no partition; left out.");
                    s_Gone++;
                    continue;
                }

                var s_Result = s_Deriver.Derive(s_Root, null, TextWriter.Null);
                foreach (var (s_Kind, s_Keys) in s_Result.Entries)
                {
                    if (!s_Entries.TryGetValue(s_Kind, out var s_Into))
                        s_Entries[s_Kind] = s_Into = new List<string>();
                    var s_Have = s_Into.ToHashSet();
                    s_Into.AddRange(s_Keys.Where(s_Have.Add));
                }
            }

            var s_Out = s_Entries.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.Select(s_Deriver.ToReference)
                .Select(p_R => new Dictionary<string, string>
                {
                    ["PartitionGuid"] = p_R.PartitionGuid.ToString(),
                    ["InstanceGuid"] = p_R.InstanceId is RimeLib.Serialization.DataContainerId.Guid s_G ? s_G.Id.ToString() : p_R.InstanceId.ToString()!,
                }).ToList());
            File.WriteAllText(Destination.FullName, JsonConvert.SerializeObject(s_Out, Formatting.Indented));
            p_Writer.WriteLine($"derive_roots_registry: {s_Roots.Count - s_Gone} root(s); "
                + string.Join(", ", s_Out.Select(p_P => $"{p_P.Key} {p_P.Value.Count}")) + $" -> {Destination.FullName}");
            return true;
        }
    }
}
