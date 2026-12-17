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

/// <summary>DVRMomentEvent, in Havana, Warsaw.</summary>
public interface IDVRMomentEvent : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	string MomentId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Moments MomentType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SecondsDurationTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SecondsStartTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VariableTiming { get; set; }
}
