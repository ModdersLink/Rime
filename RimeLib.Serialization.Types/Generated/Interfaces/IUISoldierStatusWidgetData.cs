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

/// <summary>UISoldierStatusWidgetData, in Havana, Warsaw.</summary>
public interface IUISoldierStatusWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AmmoAnimationDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AmmoAnimationTargetScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxGrenadesToDisplay { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ReloadAreaHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	float ReloadAreaSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SoldierHealthAnimationDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SoldierHealthAnimationStartMinChange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SoldierHealthAnimationTargetScale { get; set; }
	/// <summary>In Havana.</summary>
	int SoldierHealthPulseThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleHealthAnimationDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleHealthAnimationTargetScale { get; set; }
	/// <summary>In Havana.</summary>
	int VehicleHealthPulseThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponTypeAlphaAnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponTypeAnimationDuration { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponTypeAnimationTargetScale { get; set; }
}
