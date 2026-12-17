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

/// <summary>SoldierBreathControlComponentData, in Havana, Warsaw.</summary>
public interface ISoldierBreathControlComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float PenaltyMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PenaltyTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReleaseTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TransitionCurveShape { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TransitionTime { get; set; }
}
