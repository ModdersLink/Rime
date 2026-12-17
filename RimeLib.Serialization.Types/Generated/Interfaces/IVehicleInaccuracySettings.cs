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

/// <summary>VehicleInaccuracySettings, in Warsaw.</summary>
public interface IVehicleInaccuracySettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	float EndOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float ResetDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ResetOnReTarget { get; set; }
	/// <summary>In Warsaw.</summary>
	float StartOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	float TimeUntilAccurate { get; set; }
}
