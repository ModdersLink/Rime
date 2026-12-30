using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class PartitionImportReader : IPartitionImportReader
{
    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public (GUID Partition, IReadOnlyCollection<GUID> Imports) ReadImports(IObjectVariant p_Variant)
    {
        return EbxFile.ReadPartitionImports(p_Variant);
    }

    public string? ReadPrimaryTypeName(IObjectVariant p_Variant) => EbxFile.ReadPrimaryTypeName(p_Variant);

    public (GUID Partition, string? PrimaryType, IReadOnlyCollection<GUID> Imports) ReadIdentity(IObjectVariant p_Variant) =>
        EbxFile.ReadIdentity(p_Variant);

    public virtual VehicleMenu? ReadVehicleMenu(IObjectVariant p_Variant)
    {
        using var s_Reader = new EbxReader(GameTypes.Default(EngineType.Frostbite2_0));
        return s_Reader.ParsePartition("", p_Variant).Instances.OfType<IVehicleEntityData>().FirstOrDefault()?.HudData is { } s_Hud
            ? new VehicleMenu(s_Hud.MinimapIcon.ToString().Replace("UIHudIcon_", ""), s_Hud.VehicleItemHash)
            : null;
    }
}
