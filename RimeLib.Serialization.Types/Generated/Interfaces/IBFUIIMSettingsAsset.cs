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

/// <summary>BFUIIMSettingsAsset, in Havana, Warsaw.</summary>
public interface IBFUIIMSettingsAsset : IUIIMSettingsAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIAirRadarConfiguration AirRadarConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIButtonsTextureAtlasAsset> ButtonsTextureAtlas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIChatConfiguration ChatConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIDeployConfiguration DeployCfg { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIMinimapIconTextureAtlasAsset> IconAtlas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> KeyboardKeyFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIMinimapIconConfiguration MapIconCfg { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldIconConfiguration WorldIconCfg { get; set; }
}
