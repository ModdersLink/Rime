using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Json;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Reads partitions of the whole installed game, whatever is mounted. The request: {cache, partitions: [names or identifiers]}, cache being the folder of catalog_assets, " +
                        "whose index has the identifiers. Writes partitions.json: {partitions, missing}, the partitions being complete JSON as build_level_bundle takes them.")]
    public class ReadPartitionsCommand : JsonCommand<PartitionsRequest>
    {
        // An indented partition is several times larger.
        private static readonly JsonSerializerOptions s_ReportOptions = new(CommandJson.Options) { WriteIndented = false };

        protected override JsonSerializerOptions ReportOptions => s_ReportOptions;

        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "partitions.json");

        protected override object Run(GameContext p_Game, PartitionsRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (p_Request.Cache is not { } s_Cache || !Path.IsPathFullyQualified(s_Cache))
                throw new BuildException(BuildError.InvalidInput, "Give the cache as an absolute folder.", Field: "cache");

            if (p_Request.Partitions is not { Count: > 0 } s_Wanted)
                throw new BuildException(BuildError.InvalidInput, "Name the partitions to read.", Field: "partitions");

            var s_Base = (BaseContext)p_Game.Parent!;
            var s_Mounter = s_Base.WholeGame(p_Game.GetMounter());
            var s_Reader = s_Base.PartitionsOf(s_Mounter).Reader;

            var s_Ids = s_Wanted.Where(p_Partition => Guid.TryParse(p_Partition, out _)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Names = s_Ids.Count == 0 ? null : AssetCatalog.For(s_Cache).NamesOf(s_Mounter, s_Ids);

            var s_Partitions = new List<JsonElement>();
            var s_Missing = new List<string>();

            foreach (var s_Partition in s_Wanted)
            {
                var s_Name = s_Ids.Contains(s_Partition) ? s_Names!.GetValueOrDefault(s_Partition) : s_Partition.ToLowerInvariant();

                if (s_Name == null || !s_Mounter.TryGetPartition(s_Name, out var s_Found))
                {
                    s_Missing.Add(s_Partition);
                    continue;
                }

                var s_Json = s_Reader.FromPartitionObject(s_Name, s_Found.FirstVariant).ToJsonString();
                s_Partitions.Add(JsonSerializer.Deserialize<JsonElement>(s_Json));
            }

            return new PartitionsReport(s_Partitions, s_Missing);
        }
    }

    /// <param name="Cache">An absolute folder.</param>
    /// <param name="Partitions">Names or identifiers.</param>
    public sealed record PartitionsRequest(string? Cache = null, List<string>? Partitions = null);

    /// <param name="Partitions">In the order of the request, without those that the game does not have.</param>
    /// <param name="Missing">Those, as the request has them.</param>
    public sealed record PartitionsReport(List<JsonElement> Partitions, List<string> Missing);
}
