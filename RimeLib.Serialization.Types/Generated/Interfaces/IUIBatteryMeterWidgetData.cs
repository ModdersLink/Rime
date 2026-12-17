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

/// <summary>UIBatteryMeterWidgetData, in Warsaw.</summary>
public interface IUIBatteryMeterWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	uint BarNumber { get; set; }
	/// <summary>In Warsaw.</summary>
	float BarSpacing { get; set; }
	/// <summary>In Warsaw.</summary>
	string BarTexture { get; set; }
	/// <summary>In Warsaw.</summary>
	float BarsOffsetX { get; set; }
	/// <summary>In Warsaw.</summary>
	float BarsOffsetY { get; set; }
	/// <summary>In Warsaw.</summary>
	string BatteryOutlineTexture { get; set; }
	/// <summary>In Warsaw.</summary>
	string BatteryPercentProperty { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LastBarAtZero { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OnlyFullBars { get; set; }
}
