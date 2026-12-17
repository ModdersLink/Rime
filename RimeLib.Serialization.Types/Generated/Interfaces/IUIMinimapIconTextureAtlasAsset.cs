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

/// <summary>UIMinimapIconTextureAtlasAsset, in Havana, Venice, Warsaw.</summary>
public interface IUIMinimapIconTextureAtlasAsset : IAsset
{
	List<IUIMinimapIconTexture> Icons { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string JsonData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OnDemandEnable { get; set; }
	CtrRef<ITextureAsset> TextureAtlas { get; set; }
}
