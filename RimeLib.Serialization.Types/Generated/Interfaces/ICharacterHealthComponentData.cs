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

/// <summary>CharacterHealthComponentData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterHealthComponentData : IComponentData
{
	bool IsImmortal { get; set; }
	float MaxHealth { get; set; }
	/// <summary>In Venice.</summary>
	bool RegenerateHealth { get; set; }
	/// <summary>In Venice.</summary>
	float RegenerateHealthPerSecond { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeForCorpse { get; set; }
}
