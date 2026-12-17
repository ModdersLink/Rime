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

/// <summary>VehiclePoliceLightEntityData, in Havana.</summary>
public interface IVehiclePoliceLightEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float AlphaScaleBlueFlare { get; set; }
	/// <summary>In Havana.</summary>
	float AlphaScaleRedFlare { get; set; }
	/// <summary>In Havana.</summary>
	float BlueLightIntensity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float PlaybackSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float RedLightIntensity { get; set; }
}
