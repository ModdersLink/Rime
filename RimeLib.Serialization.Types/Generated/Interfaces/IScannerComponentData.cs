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

/// <summary>ScannerComponentData, in Havana.</summary>
public interface IScannerComponentData : IOverlayComponentData
{
	/// <summary>In Havana.</summary>
	float AnalysisRadius { get; set; }
	/// <summary>In Havana.</summary>
	float AnalysisTime { get; set; }
	/// <summary>In Havana.</summary>
	string AnalyzedActionCue { get; set; }
	/// <summary>In Havana.</summary>
	string AnalyzedGack { get; set; }
	/// <summary>In Havana.</summary>
	int AnalyzedScore { get; set; }
	/// <summary>In Havana.</summary>
	string AnalyzedSummaryName { get; set; }
	/// <summary>In Havana.</summary>
	bool Armed { get; set; }
	/// <summary>In Havana.</summary>
	float AutoZoomTargetRadius { get; set; }
	/// <summary>In Havana.</summary>
	int Bounty { get; set; }
	/// <summary>In Havana.</summary>
	bool CanBeAnalyzed { get; set; }
	/// <summary>In Havana.</summary>
	bool CanScanThroughWall { get; set; }
	/// <summary>In Havana.</summary>
	string ChargesText { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ClueAsset { get; set; }
	/// <summary>In Havana.</summary>
	string ClueText { get; set; }
	/// <summary>In Havana.</summary>
	bool Disable { get; set; }
	/// <summary>In Havana.</summary>
	string EvidenceId { get; set; }
	/// <summary>In Havana.</summary>
	bool HideVisualWhenAnalyzed { get; set; }
	/// <summary>In Havana.</summary>
	bool HideVisualWhenScannerIsOff { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconBehavior { get; set; }
	/// <summary>In Havana.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState IconState { get; set; }
	/// <summary>In Havana.</summary>
	bool IsClue { get; set; }
	/// <summary>In Havana.</summary>
	bool IsStoryChar { get; set; }
	/// <summary>In Havana.</summary>
	float MaxScanRange { get; set; }
	/// <summary>In Havana.</summary>
	string NameSid { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 OcclusionOffset { get; set; }
	/// <summary>In Havana.</summary>
	ScannerOverlayEffect OverrideScannerOverlayType { get; set; }
	/// <summary>In Havana.</summary>
	bool PersistState { get; set; }
	/// <summary>In Havana.</summary>
	bool PersistedStateSendsEvents { get; set; }
	/// <summary>In Havana.</summary>
	string PortraitTextureId { get; set; }
	/// <summary>In Havana.</summary>
	bool PotentialBounty { get; set; }
	/// <summary>In Havana.</summary>
	float ResetRange { get; set; }
	/// <summary>In Havana.</summary>
	int ScannedScore { get; set; }
	/// <summary>In Havana.</summary>
	float ScannerEquipHoldTime { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 ScreenIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowDead { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowFriendly { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowHostile { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowNeutral { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowWorldIconsHud { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatsCategoryCode { get; set; }
	/// <summary>In Havana.</summary>
	string TaggedActionCue { get; set; }
	/// <summary>In Havana.</summary>
	string TaggedGack { get; set; }
	/// <summary>In Havana.</summary>
	string TaggedSubtypeName { get; set; }
	/// <summary>In Havana.</summary>
	string TaggedSummaryName { get; set; }
	/// <summary>In Havana.</summary>
	string WeaponSid { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 WorldIconOffset { get; set; }
}
