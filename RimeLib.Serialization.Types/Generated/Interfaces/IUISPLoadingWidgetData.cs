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

/// <summary>UISPLoadingWidgetData, in Havana, Warsaw.</summary>
public interface IUISPLoadingWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BlueShiftEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BlueShiftStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortPowerMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortPowerMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GreenShiftEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GreenShiftStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> IconLabelFontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RedShiftEnd { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RedShiftStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineAlphaMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineAlphaMin { get; set; }
	/// <summary>In Havana.</summary>
	float TooltipFadeTime { get; set; }
	/// <summary>In Havana.</summary>
	float TooltipTimeout { get; set; }
}
