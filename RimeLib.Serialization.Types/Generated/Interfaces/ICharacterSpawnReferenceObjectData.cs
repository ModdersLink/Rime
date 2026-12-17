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

/// <summary>CharacterSpawnReferenceObjectData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterSpawnReferenceObjectData : ISpawnReferenceObjectData
{
	bool AffectMinimapPosition { get; set; }
	bool AllowFallbackOnNextAvailabeVehicleEntry { get; set; }
	/// <summary>In Havana.</summary>
	bool ApplySensingModifiersOnSpawn { get; set; }
	/// <summary>In Venice.</summary>
	bool CheckMaxPlayersInVehicle { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableHumanProximityAwareness { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableInterrogation { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableProjectileProximityAwareness { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableSuspicionMeter { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawSelectionCount { get; set; }
	/// <summary>In Havana.</summary>
	float HearingModifier { get; set; }
	float HumanTargetPreference { get; set; }
	/// <summary>In Havana.</summary>
	HumanTargetPreferenceLevel HumanTargetPreferenceLevel { get; set; }
	/// <summary>In Venice.</summary>
	bool IgnoreVehicleIcon { get; set; }
	bool IsTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MenuShowOrder { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon MinimapIcon { get; set; }
	/// <summary>In Havana.</summary>
	string NPCIdentifier { get; set; }
	/// <summary>In Havana.</summary>
	bool OnlyCountReady { get; set; }
	/// <summary>In Venice.</summary>
	PlayerSpawnType PlayerType { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ProjectileOverride { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 SelectionIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 SelectionIconSize { get; set; }
	/// <summary>In Havana.</summary>
	float SelectionIconSpacing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowAsLabelOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowInMenu { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SpawnVisible { get; set; }
	CtrRef<IAsset> Template { get; set; }
	uint VehicleEntryIndex { get; set; }
	/// <summary>In Havana.</summary>
	float VisionAngleAboveOverride { get; set; }
	/// <summary>In Havana.</summary>
	float VisionAngleBelowOverride { get; set; }
	/// <summary>In Havana.</summary>
	float VisionModifier { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> VisualOverrideTemplate { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> VoiceOverLabels { get; set; }
}
