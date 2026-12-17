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

/// <summary>UIEmergencyTickerWidgetData, in Havana, Warsaw.</summary>
public interface IUIEmergencyTickerWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor BoostIconColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EndFreezeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScrollingSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StartFreezeTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor WarningTriangleColor { get; set; }
}
