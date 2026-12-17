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

/// <summary>CapturePointScoringHandlerData, in Havana, Venice, Warsaw.</summary>
public interface ICapturePointScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana, Warsaw.</summary>
	float CaptureContributionLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CaptureContributionTickLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CaptureDominationTickTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CapturePointLeadLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CapturePointLeadTickTime { get; set; }
	float SquadCappingBonus { get; set; }
}
