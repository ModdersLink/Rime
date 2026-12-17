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

/// <summary>UIEventLogWidgetData, in Havana, Warsaw.</summary>
public interface IUIEventLogWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float FadeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> Font { get; set; }
	/// <summary>In Havana.</summary>
	UIElementAlignment HorizonalAlignment { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor KillWeaponColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineAddCooldown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LineSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxTrackedLines { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NudgeDownDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverPopulatedLineExpiryTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnderPopulatedLineExpiryTime { get; set; }
}
