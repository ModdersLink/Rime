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

/// <summary>Ps4CountryAgeOverrides, in Havana, Warsaw.</summary>
public interface IPs4CountryAgeOverrides : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int AgeRequirement { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string CountryCode { get; set; }
}
