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

/// <summary>SquadEngageData, in Havana, Warsaw.</summary>
public interface ISquadEngageData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AllowedTargetHiddenTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CooldownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CoverFireTargetRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EngageTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FailureCooldownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FindCoverTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SecondaryTargetRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WaitingToFireTime { get; set; }
}
