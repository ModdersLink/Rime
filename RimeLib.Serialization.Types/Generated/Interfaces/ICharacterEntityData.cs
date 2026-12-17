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

/// <summary>CharacterEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterEntityData : IControllableEntityData
{
	bool CharacterLightingEnable { get; set; }
	PersonViewMode DefaultViewMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxHealth { get; set; }
	PlayerSpawnType PlayerSpawnType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICharacterSoundData> Sound { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEntityVoiceOverInfo> VoiceOverInfo { get; set; }
}
