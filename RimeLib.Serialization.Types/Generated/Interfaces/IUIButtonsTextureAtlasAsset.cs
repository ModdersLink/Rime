///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>UIButtonsTextureAtlasAsset, in Havana, Warsaw.</summary>
public interface IUIButtonsTextureAtlasAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIAxesButtonTexture> AxesTextures { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo EchapKeyTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo EmptyIconTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo EspaceKeyTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo FinKeyTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIKeysButtonTexture> KeysTextures { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIMouseButtonTexture> MouseTextures { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OnDemandEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo OrigineKeyTexture { get; set; }
	/// <summary>In Havana.</summary>
	IUITextureAtlasInfo OverrideTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIPadButtonTexture> PadTextures { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo PagePrecKeyTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo PageSuivKeyTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> TextureAtlas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUITextureAtlasInfo VerrNumKeyTexture { get; set; }
}
