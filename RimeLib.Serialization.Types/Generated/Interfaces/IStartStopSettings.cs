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

/// <summary>StartStopSettings, in Havana, Warsaw.</summary>
public interface IStartStopSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float IdealRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineOfSightTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LowerRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UpperRange { get; set; }
}
