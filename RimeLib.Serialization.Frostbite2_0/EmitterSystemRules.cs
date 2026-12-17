using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Types;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>Frostbite 2 emitter systems: an EmitterSystemAsset whose atlas infos name areas of its two atlases.</summary>
public class EmitterSystemRules : IEmitterSystemRules
{
    public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

    public EmitterSystemModel? ReadSystem(DataContainerBase p_Instance)
    {
        if (p_Instance is not IEmitterSystemAsset s_System)
            return null;

        var s_Model = new EmitterSystemModel { BaseAtlas = s_System.BaseAtlasTexture, NormalAtlas = s_System.NormalAtlasTexture };
        s_Model.Entries.AddRange(s_System.TextureInfos.Select(p_I =>
            new EmitterAtlasEntry(p_I.TextureName, new Vector2(p_I.MinUv.x, p_I.MinUv.y), new Vector2(p_I.MaxUv.x, p_I.MaxUv.y))));
        return s_Model;
    }

    public DataContainerBase CreateSystem(IGameTypes p_Game, string p_Name, GUID p_InstanceGuid, EmitterSystemModel p_System)
    {
        var s_Types = p_Game.Factory;
        var s_System = s_Types.Create<IEmitterSystemAsset>();
        s_System.Name = p_Name;
        s_System.InstanceId = new DataContainerId.Guid(p_InstanceGuid);
        s_System.BaseAtlasTexture = new CtrRef<ITextureAsset>(p_System.BaseAtlas.PartitionGuid, p_System.BaseAtlas.InstanceId);
        s_System.NormalAtlasTexture = new CtrRef<ITextureAsset>(p_System.NormalAtlas.PartitionGuid, p_System.NormalAtlas.InstanceId);

        foreach (var s_Entry in p_System.Entries)
        {
            var s_Info = s_Types.Create<IEmitterTextureAtlasInfo>();
            s_Info.TextureName = s_Entry.TextureName;
            s_Info.MinUv = new Vec2 { x = s_Entry.MinUv.X, y = s_Entry.MinUv.Y };
            s_Info.MaxUv = new Vec2 { x = s_Entry.MaxUv.X, y = s_Entry.MaxUv.Y };
            s_System.TextureInfos.Add(s_Info);
        }

        return (DataContainerBase)s_System;
    }

    public string? GetTextureAssetName(DataContainerBase p_Instance) => (p_Instance as ITextureAsset)?.Name;

    public DataContainerBase CreateTextureAsset(IGameTypes p_Game, string p_Name, GUID p_InstanceGuid)
    {
        var s_Asset = p_Game.Factory.Create<ITextureAsset>();
        s_Asset.Name = p_Name;
        s_Asset.InstanceId = new DataContainerId.Guid(p_InstanceGuid);
        return (DataContainerBase)s_Asset;
    }

    public IEnumerable<string> GetEmitterTextureNames(DataContainerBase p_Instance)
    {
        if (p_Instance is IUpdateTextureCoordsData s_Coords)
            yield return s_Coords.TextureInfo1.TextureName;
    }
}
