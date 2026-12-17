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

/// <summary>EntryComponentData, in Havana, Venice, Warsaw.</summary>
public interface IEntryComponentData : IComponentData
{
	CtrRef<IGameAIEntryData> AIData { get; set; }
	/// <summary>In Havana.</summary>
	List<int> ActivityList { get; set; }
	/// <summary>In Havana.</summary>
	float ActivityTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowRagdollFromEntry { get; set; }
	float EnterImpulse { get; set; }
	EntryClass EntryClass { get; set; }
	CtrRef<IEntryComponentSoundData> EntryComponentSound { get; set; }
	int EntryOrderNumber { get; set; }
	float EntryRadius { get; set; }
	EntrySpottingSettings EntrySpottingSettings { get; set; }
	bool ForbiddenForHuman { get; set; }
	/// <summary>In Havana.</summary>
	bool GamePadRecenterActive { get; set; }
	/// <summary>In Venice.</summary>
	bool HideSoldierForPassengers { get; set; }
	IEntryComponentHudData HudData { get; set; }
	CtrRef<IEntryInputActionMapsData> InputConceptDefinition { get; set; }
	RefArray<IInputCurveData> InputCurves { get; set; }
	CtrRef<IInputActionMappingsData> InputMapping { get; set; }
	bool IsAllowedToExitInAir { get; set; }
	bool IsShielded { get; set; }
	bool LockSoldierAimingToEntry { get; set; }
	int NumberOfStances { get; set; }
	IPoseConstraintsData PoseConstraints { get; set; }
	/// <summary>In Havana.</summary>
	float RecenteringRate { get; set; }
	bool Show1pSoldierInEntry { get; set; }
	bool Show1pSoldierInEntryForPlayerOnly { get; set; }
	bool Show3pSoldierWeaponInEntry { get; set; }
	bool ShowSoldierGearInEntry { get; set; }
	bool ShowSoldierInEntry { get; set; }
	bool ShowSoldierWeaponInEntry { get; set; }
	Vec3 SoldierOffset { get; set; }
	float SoldierTransitionInvisbleTime { get; set; }
	bool StancesEnabled { get; set; }
	/// <summary>In Havana.</summary>
	bool UseGamePadRecentering { get; set; }
}
