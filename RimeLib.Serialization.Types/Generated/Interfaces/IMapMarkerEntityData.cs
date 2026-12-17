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

/// <summary>MapMarkerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMapMarkerEntityData : ISpatialEntityData
{
	/// <summary>In Havana.</summary>
	int BagNumber { get; set; }
	Vec3 BaseTransform { get; set; }
	/// <summary>In Havana.</summary>
	float BlinkRate { get; set; }
	float BlinkTime { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Havana, Venice.</summary>
	bool FlagControlMarker { get; set; }
	float FocusPointRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int FocusPriority { get; set; }
	float HideRadius { get; set; }
	UIHudIcon HudIcon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWorldIconBehavior> IconBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	float InstantFlagReturnRadius { get; set; }
	bool IsFocusPoint { get; set; }
	bool IsVisible { get; set; }
	MapMarkerType MarkerType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string NameLetter { get; set; }
	int NrOfEntries { get; set; }
	int NrOfPassengers { get; set; }
	bool OnlyShowSnapped { get; set; }
	/// <summary>In Warsaw.</summary>
	bool OverrideVisibleForTeamInSpectator { get; set; }
	TeamId OwnerTeam { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PositionStatic { get; set; }
	float Progress { get; set; }
	float ProgressMinTime { get; set; }
	float ProgressPlayerSpeedUpPercentage { get; set; }
	float ProgressTime { get; set; }
	float ProgressTime1Player { get; set; }
	/// <summary>In Warsaw.</summary>
	float PulseTimeLength { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ServerControlledPosition { get; set; }
	bool ShowAirTargetBox { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowDistanceInText { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowOnRadar { get; set; }
	bool ShowProgress { get; set; }
	float ShowRadius { get; set; }
	string Sid { get; set; }
	bool Snap { get; set; }
	/// <summary>In Havana.</summary>
	bool StartBlinkingOnShow { get; set; }
	uint TrackedPlayersInRange { get; set; }
	float TrackingPlayerRange { get; set; }
	bool UseMarkerTransform { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UsePulseTimeLength { get; set; }
	float VerticalOffset { get; set; }
	TeamId VisibleForTeam { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform VisualTransform { get; set; }
}
