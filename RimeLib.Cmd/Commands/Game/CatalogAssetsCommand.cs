using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Searches every EBX partition the installed game ships, from an index kept in a cache folder and refreshed in the background. " +
                        "The request: {cache, search, category, type, meshes, offset, limit, map, partitions}, cache being an absolute folder; an empty category lists the high-level categories. " +
                        "Writes catalog.json: {total, items, indexing, error, categories, types, categoryTypes, motionBuilder}, categoryTypes being every category in browser order with its indexed types, and motionBuilder, the number of the builder of weapon motions.")]
    public class CatalogAssetsCommand : JsonCommand<CatalogRequest>
    {
        private const int c_MaxLimit = 500;

        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "catalog.json");

        protected override object Run(GameContext p_Game, CatalogRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (p_Request.Cache is not { } s_Cache || !Path.IsPathFullyQualified(s_Cache))
                throw new BuildException(BuildError.InvalidInput, "Give the cache as an absolute folder.", Field: "cache");

            if (p_Request.Offset < 0 || p_Request.Limit < 0)
                throw new BuildException(BuildError.InvalidInput, "Give a non-negative offset and limit.", Field: p_Request.Offset < 0 ? "offset" : "limit");

            return AssetCatalog.For(s_Cache).Query(p_Game.GetMounter(), p_Request.Search ?? "", p_Request.Category ?? "", p_Request.Type ?? "",
                p_Request.Meshes is { Count: > 0 } s_Meshes ? s_Meshes : null, p_Request.Offset, System.Math.Min(p_Request.Limit, c_MaxLimit),
                p_Request.Map?.ToUpperInvariant() ?? "", p_Request.Partitions);
        }
    }

    /// <summary>A page of the catalog: the rows that match search, category and type, from offset.</summary>
    /// <param name="Meshes">The instances of the meshes of an object. Only the object variations that one superbundle has for all of them are listed, with that superbundle as their source.</param>
    public sealed record CatalogRequest(string? Cache = null, string? Search = null, string? Category = null, string? Type = null,
        List<Guid>? Meshes = null, int Offset = 0, int Limit = 100, string? Map = null, List<string>? Partitions = null);
}
