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

/// <summary>FireLogicData, in Havana, Venice, Warsaw.</summary>
public interface IFireLogicData : IEbxSerializable
{
	bool AlwaysAutoReload { get; set; }
	float AutomaticDelay { get; set; }
	IBoltActionData BoltAction { get; set; }
	float ClientFireRateMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	float DelayBetweenBursts { get; set; }
	FireLogicType FireLogicType { get; set; }
	IList<FireLogicType> FireLogicTypeArray { get; set; }
	bool ForceReloadActionOnFireTrigger { get; set; }
	IHoldAndReleaseData HoldAndRelease { get; set; }
	bool HoldOffReloadUntilFireRelease { get; set; }
	bool HoldOffReloadUntilZoomRelease { get; set; }
	float PreFireDelay { get; set; }
	/// <summary>In Warsaw.</summary>
	float PreFireDelayZoomed { get; set; }
	/// <summary>In Warsaw.</summary>
	float PreFireRequireHold { get; set; }
	/// <summary>In Havana.</summary>
	float QuickSwitchBackDelay { get; set; }
	float RateOfFire { get; set; }
	float RateOfFireForBurst { get; set; }
	IRecoilData Recoil { get; set; }
	float ReloadDelay { get; set; }
	ReloadLogic ReloadLogic { get; set; }
	float ReloadThreshold { get; set; }
	float ReloadTime { get; set; }
	float ReloadTimeBulletsLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> ReloadTimerArray { get; set; }
	ReloadType ReloadType { get; set; }
	float TriggerPullWeight { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ZoomTransitionDisableFire { get; set; }
}
