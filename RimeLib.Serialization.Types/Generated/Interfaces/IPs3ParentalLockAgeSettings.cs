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

/// <summary>Ps3ParentalLockAgeSettings, in Havana, Venice, Warsaw.</summary>
public interface IPs3ParentalLockAgeSettings : IEbxSerializable
{
	IPs3AgeLevels AgeLevels { get; set; }
	CtrRef<IPs3ParentalLockAgeSettingsOverrides> CountryOverrides { get; set; }
	string Region { get; set; }
}
