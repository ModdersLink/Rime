using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization;

/// <summary>
/// Reads which partitions a partition imports without parsing it: only the header and the import
/// table, which are at the start of the ebx. Cheap enough to run over every partition of a game, for
/// questions like "who outside this level refers to this asset".
/// </summary>
public interface IPartitionImportReader : IEngineInterface
{
    /// <summary>
    /// The partition's GUID and the distinct GUIDs of the partitions it imports from.
    /// </summary>
    (GUID Partition, IReadOnlyCollection<GUID> Imports) ReadImports(IObjectVariant p_Variant);

    /// <summary>The type name of the partition's primary instance, read without parsing the partition.</summary>
    string? ReadPrimaryTypeName(IObjectVariant p_Variant);

    /// <summary>
    /// The partition's GUID, its primary instance's type name and the distinct GUIDs of the partitions it imports from, read
    /// without parsing the partition.
    /// </summary>
    (GUID Partition, string? PrimaryType, IReadOnlyCollection<GUID> Imports) ReadIdentity(IObjectVariant p_Variant)
    {
        var (s_Id, s_Imports) = ReadImports(p_Variant);
        return (s_Id, ReadPrimaryTypeName(p_Variant), s_Imports);
    }

    /// <summary>
    /// How the game shows the vehicle of a partition to players. Null when the game or the partition does not say it. Unlike
    /// the others, this parses the partition.
    /// </summary>
    VehicleMenu? ReadVehicleMenu(IObjectVariant p_Variant) => null;
}

/// <summary>Icon is the name of the vehicle's icon on the map, such as Tank. Identifier finds its name in the texts of the menus.</summary>
public sealed record VehicleMenu(string Icon, uint Identifier);
