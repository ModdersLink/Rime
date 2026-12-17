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

/// <summary>FollowConstantData, in Venice.</summary>
public interface IFollowConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float DistanceFromPlayerBeforeTeleport { get; set; }
	/// <summary>In Venice.</summary>
	float FollowAiInCombatMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FollowAiMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FollowHumanInCombatMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FollowHumanMaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	float FollowInertia { get; set; }
	/// <summary>In Venice.</summary>
	float FollowMimicPoseDistance { get; set; }
	/// <summary>In Venice.</summary>
	float LookAwayAngle { get; set; }
}
