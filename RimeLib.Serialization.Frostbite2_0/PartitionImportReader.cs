using System.Collections.Generic;
using System.Linq;
using fb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class PartitionImportReader : IPartitionImportReader
{
    public EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2_0 };
    }

    public (GUID Partition, IReadOnlyCollection<GUID> Imports) ReadImports(IObjectVariant p_Variant)
    {
        return EbxReader.ReadPartitionImports(p_Variant);
    }

    public string? ReadPrimaryTypeName(IObjectVariant p_Variant) => EbxReader.ReadPrimaryTypeName(p_Variant);

    public (GUID Partition, string? PrimaryType, IReadOnlyCollection<GUID> Imports) ReadIdentity(IObjectVariant p_Variant) =>
        EbxReader.ReadIdentity(p_Variant);

    public VehicleMenu? ReadVehicleMenu(IObjectVariant p_Variant)
    {
        using var s_Reader = new EbxReader();
        return s_Reader.ParsePartition("", p_Variant).Instances.OfType<VehicleEntityData>().FirstOrDefault()?.HudData is { } s_Hud
            ? new VehicleMenu(s_Hud.MinimapIcon.ToString().Replace("UIHudIcon_", ""), s_Hud.VehicleItemHash)
            : null;
    }
}
