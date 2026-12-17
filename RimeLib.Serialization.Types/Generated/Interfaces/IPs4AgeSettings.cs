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

/// <summary>Ps4AgeSettings, in Havana, Warsaw.</summary>
public interface IPs4AgeSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IPs4CountryAgeOverrides> AgeOverrides { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DefaultAgeRequirement { get; set; }
}
