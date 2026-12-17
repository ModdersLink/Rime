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

/// <summary>TireTrailConfiguration, in Warsaw.</summary>
public interface ITireTrailConfiguration : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool FadeBasedOnSlip { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IWheelComponentData> LeftWheelComponent { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MirrorUVs { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IWheelComponentData> RightWheelComponent { get; set; }
	/// <summary>In Warsaw.</summary>
	float SectionWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ITireTrailVehicleSkidMarkConfigData> SkidMarkData { get; set; }
	/// <summary>In Warsaw.</summary>
	float TrailOffset { get; set; }
}
