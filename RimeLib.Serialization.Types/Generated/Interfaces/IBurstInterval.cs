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

/// <summary>BurstInterval, in Havana, Warsaw.</summary>
public interface IBurstInterval : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float BurstLength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BurstLengthVariation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeBetweenBursts { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeBetweenBurstsVariation { get; set; }
}
