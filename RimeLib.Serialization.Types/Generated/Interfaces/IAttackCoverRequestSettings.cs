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

/// <summary>AttackCoverRequestSettings, in Havana, Warsaw.</summary>
public interface IAttackCoverRequestSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceToTargetCompromisedThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve MaximumInitialDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumTimeInCoverAfterTargetLost { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumTimeInCoverToRequest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaximumTimeIntervalToRequestProtectiveCover { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumDistanceToTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve MinimumInitialDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumTimeInCoverAfterTargetLost { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumTimeInCoverToRequest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumTimeIntervalToRequestProtectiveCover { get; set; }
}
