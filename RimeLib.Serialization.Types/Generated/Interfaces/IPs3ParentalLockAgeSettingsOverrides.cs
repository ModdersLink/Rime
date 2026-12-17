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

/// <summary>Ps3ParentalLockAgeSettingsOverrides, in Havana, Venice, Warsaw.</summary>
public interface IPs3ParentalLockAgeSettingsOverrides : IDataContainer
{
	List<IPs3ParentalLockAgeSettingsForCountry> Overrides { get; set; }
}
