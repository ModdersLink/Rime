using System;
using System.Collections.Generic;
using System.Reflection;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>The partitions of a mounted game, for what a conversion works out by comparing two games.</summary>
/// <param name="Names">The name of every partition.</param>
/// <param name="Read">Reads a partition by name, or none where the game has none of it.</param>
/// <param name="Types">The types of the game, or none for its engine's default game.</param>
/// <param name="ReadById">Reads a partition by its id, or none where the game has none of it.</param>
public sealed record GameContent(IEnumerable<string> Names, Func<string, DatabasePartitionBase?> Read, Func<GUID, DatabasePartitionBase?> ReadById, Assembly? Types = null);
