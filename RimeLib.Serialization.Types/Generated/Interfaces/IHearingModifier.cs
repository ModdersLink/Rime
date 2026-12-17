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

/// <summary>HearingModifier, in Havana, Warsaw.</summary>
public interface IHearingModifier : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float SensingExplosionDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingGrenadeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingHumanDrivenVehicleDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingShotFiredDistance { get; set; }
}
