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

/// <summary>CapturePointEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICapturePointEntityData : ISpatialEntityData
{
	float AddedMultiplierPerPlayer { get; set; }
	int AreaValue { get; set; }
	List<IAreaValueTeam> AreaValues { get; set; }
	/// <summary>In Havana.</summary>
	int AttachDataIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CTFBase { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CTFSoldier1PCarriedFlag { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IObjectBlueprint> CTFSoldierCarriedFlag { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IObjectBlueprint> CTFVehicleCarriedFlag { get; set; }
	/// <summary>In Havana.</summary>
	bool CallTeamIndexListenersInitial { get; set; }
	CapturableType CapturableType { get; set; }
	CtrRef<IObjectBlueprint> CapturePoint { get; set; }
	float CaptureRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	int ChainlinkOrderIndex { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana.</summary>
	bool DefaultSpawnEnabled { get; set; }
	bool DisableIfEnemyInside { get; set; }
	bool DisableWhenLosingControl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawBaseAsForwardBase { get; set; }
	bool Enabled { get; set; }
	int EnemyTicketLossWhenCaptured { get; set; }
	RefArray<IObjectBlueprint> FlagTemplates { get; set; }
	/// <summary>In Havana, Venice.</summary>
	bool ForceSnap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceSpawnAtVehicle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForcedBlink { get; set; }
	float HideRadius { get; set; }
	bool HoistFlag { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWorldIconBehavior> IconBehavior { get; set; }
	TeamId InitialOwnerTeam { get; set; }
	/// <summary>In Havana.</summary>
	bool InitialOwnerTeamResetOnChanged { get; set; }
	bool IntruderWarning { get; set; }
	string IntruderWarningSID { get; set; }
	bool IsCapturedInUpperSphere { get; set; }
	/// <summary>In Havana.</summary>
	bool IsVIPSpawn { get; set; }
	bool IsVisible { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LocationNameSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LocationTextSid { get; set; }
	bool LoseControlWhenNotClose { get; set; }
	int MaxCaptureMultiplier { get; set; }
	int MinNrToTakeControl { get; set; }
	/// <summary>In Venice.</summary>
	float Modify3DIconVerticalOffset { get; set; }
	int OnlyTakeableByTeam { get; set; }
	bool RemoveWhenCaptured { get; set; }
	float ReturnMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	bool SeesawCapturing { get; set; }
	bool ShowOnMinimap { get; set; }
	float ShowRadius { get; set; }
	uint SpawnMenuListOrdinal { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SpeedupUnlockAsset { get; set; }
	bool StartAtBottom { get; set; }
	int TimeToGetControl { get; set; }
	int TimeToLoseControl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CapturePointUIType UiType { get; set; }
	/// <summary>In Havana.</summary>
	bool UseAlternateGeometry { get; set; }
	bool UseAreaValuesPerTeam { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseMirroredVehicleLayout { get; set; }
	/// <summary>In Havana.</summary>
	bool UsesRelativeGeometry { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VerticalOffset { get; set; }
}
