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

/// <summary>CharacterMeleeBinding, in Havana, Venice, Warsaw.</summary>
public interface ICharacterMeleeBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef DefendMelee { get; set; }
	IAntRef MeleeActive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef MeleeKill { get; set; }
	IAntRef OtherActor { get; set; }
	IAntRef SelfActor { get; set; }
	IAntRef TriggerMelee { get; set; }
}
