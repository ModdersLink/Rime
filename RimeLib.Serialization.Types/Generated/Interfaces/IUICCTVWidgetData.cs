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

/// <summary>UICCTVWidgetData, in Havana, Warsaw.</summary>
public interface IUICCTVWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana.</summary>
	IUIElementColor CCTVColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ColorScanlinePower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ColorScanlineSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ColorScanlineWrapAmount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortMaxTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistortMinTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableNoise { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExternalPowerSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NoiseSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Power { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RDistortAmount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RgbContrast { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RgbSaturation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlinePower { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScanlineWrapAmount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TVNoiseSpeed { get; set; }
}
