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

/// <summary>EvasiveBucketTimeSettings, in Havana, Warsaw.</summary>
public interface IEvasiveBucketTimeSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<float> CrouchDamageBucketTimes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> MovingVehicleDamageBucketTimes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MovingVehicleSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> ProneDamageBucketTimes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> SprintDamageBucketTimes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SprintSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> VehicleStillDamageBucketTimes { get; set; }
}
