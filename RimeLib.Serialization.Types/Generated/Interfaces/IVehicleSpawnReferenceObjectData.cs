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

/// <summary>VehicleSpawnReferenceObjectData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleSpawnReferenceObjectData : ISpawnReferenceObjectData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AIAllowedToFollowHumanInVehicle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AIUseExitPoints { get; set; }
	int ActiveStance { get; set; }
	int ActiveStanceEntryIndex { get; set; }
	bool AffectedByImpulse { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform AirDropCarrierTransform { get; set; }
	bool ApplyDamageToAbandonedVehicles { get; set; }
	float BotBailOutDelay { get; set; }
	float BotBailWhenHealthBelow { get; set; }
	/// <summary>In Havana, Venice.</summary>
	bool DisregardSpawnAllowedSetting { get; set; }
	/// <summary>In Havana.</summary>
	bool DisregardSpawnAllowedSettingDynamic { get; set; }
	bool EnableAvailableSeatOutput { get; set; }
	EntryEnterRestriction EnterRestriction { get; set; }
	float KeepAliveRadius { get; set; }
	float RespawnRange { get; set; }
	bool SetTeamOnSpawn { get; set; }
	float TimeUntilAbandoned { get; set; }
	float TimeUntilAbandonedIsDestroyed { get; set; }
	/// <summary>In Havana.</summary>
	float TimeUntilUnoccupied { get; set; }
	float VehicleIsNearDistance { get; set; }
	float WreckDuration { get; set; }
}
