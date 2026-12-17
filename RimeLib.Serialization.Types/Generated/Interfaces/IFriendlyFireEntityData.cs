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

/// <summary>FriendlyFireEntityData, in Venice, Warsaw.</summary>
public interface IFriendlyFireEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	float DecayRate { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float EnemyCommitmentAllocation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FailureThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FriendlyCommitmentAllocation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxCommitment { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IList<TeamId> Teams { get; set; }
}
