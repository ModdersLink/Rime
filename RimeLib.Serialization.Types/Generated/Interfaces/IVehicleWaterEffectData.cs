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

/// <summary>VehicleWaterEffectData, in Venice, Warsaw.</summary>
public interface IVehicleWaterEffectData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IEffectBlueprint> Effect { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Position { get; set; }
}
