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

/// <summary>EngineConfigData, in Havana, Venice, Warsaw.</summary>
public interface IEngineConfigData : IDataContainer
{
	IBoost Boost { get; set; }
	float EnginePowerMultiplier { get; set; }
	float InternalAccelerationFactor { get; set; }
	float InternalDeaccelerationFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxReverseSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxVehicleHeightOffset { get; set; }
	Vec3 Position { get; set; }
	List<float> RpmCurvePoints { get; set; }
	float RpmCut { get; set; }
	float RpmMax { get; set; }
	float RpmMin { get; set; }
	List<float> TorqueCurvePoints { get; set; }
}
