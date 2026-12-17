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

/// <summary>TireTrailVehicleSkidMarkConfigData, in Warsaw.</summary>
public interface ITireTrailVehicleSkidMarkConfigData : IDataContainerPolicyAsset
{
	/// <summary>In Warsaw.</summary>
	float BrakeSkidLongSlipMaxIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float BrakeSkidLongSlipMinIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float BrakeSkidLongSlipPeakRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float BrakeSkidLongSlipRatioThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	IMaterialDecl GripMaterialPair { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLatSlipAngleThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLatSlipMaxIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLatSlipMinIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLatSlipPeakAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLongSlipMaxIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLongSlipMinIntensity { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLongSlipPeakRatio { get; set; }
	/// <summary>In Warsaw.</summary>
	float SkidLongSlipRatioThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	IMaterialDecl SlipMaterialPair { get; set; }
}
