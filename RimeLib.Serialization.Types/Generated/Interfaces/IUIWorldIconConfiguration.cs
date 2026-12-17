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

/// <summary>UIWorldIconConfiguration, in Havana, Warsaw.</summary>
public interface IUIWorldIconConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IUIColorConfiguration> ColorBlindModes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIGrenadeConfiguration GrenadeCfg { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUINametagConfiguration> HardcoreNametagCfg { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HudButtonPromptFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> HudFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUILockingConfiguration LockingCfg { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> MapFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUINametagConfiguration> NametagCfg { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ObjHudIconOffset_Dist { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ObjHudIconOffset_Dist_Interacting { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ObjHudIconOffset_Label { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ObjHudIconOffset_Label_IfDist { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ObjHudIconOffset_Label_Interacting { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ObjHudIconOrderLabelOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RequestIconBlinkRate { get; set; }
	/// <summary>In Havana.</summary>
	float SPFriendlyFireNameDisplayDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUINametagConfiguration> SPNametagCfg { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIShieldIconConfiguration ShieldIconCfg { get; set; }
	/// <summary>In Havana.</summary>
	List<IUIElementColor> SpectatorCustomTeamColorList { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIColorConfiguration StdColors { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIWorldZoneDistanceConfiguration ZoneDistanceCfg { get; set; }
}
