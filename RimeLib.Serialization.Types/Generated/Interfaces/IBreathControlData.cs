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

/// <summary>BreathControlData, in Venice, Warsaw.</summary>
public interface IBreathControlData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float BreathControlPenaltyMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float BreathControlPenaltyTimeout { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float BreathControlReleaseTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float BreathControlTime { get; set; }
}
