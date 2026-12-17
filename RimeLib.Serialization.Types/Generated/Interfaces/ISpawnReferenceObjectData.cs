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

/// <summary>SpawnReferenceObjectData, in Havana, Venice, Warsaw.</summary>
public interface ISpawnReferenceObjectData : IReferenceObjectData
{
	/// <summary>In Venice.</summary>
	LinearTransform AirdropTransform { get; set; }
	bool AutoSpawn { get; set; }
	bool ClearBangersOnSpawn { get; set; }
	LinearTransform ControllableInput { get; set; }
	LinearTransform ControllableTransform { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IExtraSpawnData> ExtraSpawnData { get; set; }
	bool InitialAutoSpawn { get; set; }
	float InitialSpawnDelay { get; set; }
	/// <summary>In Venice.</summary>
	float InitialVelocity { get; set; }
	/// <summary>In Venice.</summary>
	bool IsDynamicSpawn { get; set; }
	string LocationNameSid { get; set; }
	string LocationTextSid { get; set; }
	bool LockedTeam { get; set; }
	int MaxCount { get; set; }
	int MaxCountSimultaneously { get; set; }
	bool OnlySendEventForHumanPlayers { get; set; }
	/// <summary>In Venice.</summary>
	bool OverwriteThrottle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool QueueSpawnEvent { get; set; }
	bool ReturnControlOnIdle { get; set; }
	float RotationPitch { get; set; }
	float RotationRoll { get; set; }
	float RotationYaw { get; set; }
	bool SendWeaponEvents { get; set; }
	float SpawnAreaRadius { get; set; }
	/// <summary>In Havana.</summary>
	float SpawnClearRadius { get; set; }
	float SpawnDelay { get; set; }
	bool SpawnProtectionCheckAllTeams { get; set; }
	uint SpawnProtectionFriendlyKilledCount { get; set; }
	float SpawnProtectionFriendlyKilledTime { get; set; }
	float SpawnProtectionRadius { get; set; }
	int TakeControlEntryIndex { get; set; }
	bool TakeControlOnTransformChange { get; set; }
	TeamId Team { get; set; }
	float Throttle { get; set; }
	int TotalCountSimultaneouslyOfType { get; set; }
	bool TryToSpawnOutOfSight { get; set; }
	bool UseAsSpawnPoint { get; set; }
}
