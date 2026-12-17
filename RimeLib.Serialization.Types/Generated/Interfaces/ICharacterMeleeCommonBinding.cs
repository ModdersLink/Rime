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

/// <summary>CharacterMeleeCommonBinding, in Havana, Venice, Warsaw.</summary>
public interface ICharacterMeleeCommonBinding : IEbxSerializable
{
	IAntRef CloseToTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef DefendEnabled { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FastTakedown { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeTakeDownVariant { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeTakedown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef IsTimeToKill { get; set; }
	IAntRef MeleeAborted { get; set; }
	IAntRef MeleeAngle { get; set; }
	IAntRef MeleeDefenceTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef MeleeDirection { get; set; }
	IAntRef MeleeDistance { get; set; }
	IAntRef MeleeSequenceTime { get; set; }
	IAntRef MeleeType { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef MeleeWeaponClass { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef RestrainDefendEnded { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef Restrained { get; set; }
}
