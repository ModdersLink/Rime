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

/// <summary>EvasionSettings, in Havana.</summary>
public interface IEvasionSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float DeathReactionDistance { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings DeathReactionGrenadeTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings DeathReactionSideStepAndFireTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings DeathReactionTakeCoverTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	float DeathReactionTime { get; set; }
	/// <summary>In Havana.</summary>
	IDodgeEvasionSettings DodgeSettings { get; set; }
	/// <summary>In Havana.</summary>
	float EvasionValidTimeAfterShot { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCoverDistanceDeathReaction { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCoverDistanceNarrowCone { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCoverDistanceWideCone { get; set; }
	/// <summary>In Havana.</summary>
	float MaxCoverRemanTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinCoverDistanceDeathReaction { get; set; }
	/// <summary>In Havana.</summary>
	float MinCoverDistanceNarrowCone { get; set; }
	/// <summary>In Havana.</summary>
	float MinCoverDistanceWideCone { get; set; }
	/// <summary>In Havana.</summary>
	float MinCoverRemanTime { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings NarrowDodgeTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	float NarrowEvasionAngle { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings NarrowSideStepAndFireTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings NarrowTakeCoverTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	float WideEvasionAngle { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings WideSideStepAndFireTokenSettings { get; set; }
	/// <summary>In Havana.</summary>
	IEvasionTokenSettings WideTakeCoverTokenSettings { get; set; }
}
