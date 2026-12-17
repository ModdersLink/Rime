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

/// <summary>UpdateAgeData, in Havana, Venice, Warsaw.</summary>
public interface IUpdateAgeData : IProcessorData
{
	float Lifetime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RandomLifetimeScale { get; set; }
}
