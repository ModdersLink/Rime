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

/// <summary>UINametagConfiguration, in Havana, Warsaw.</summary>
public interface IUINametagConfiguration : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	float ActiveBlinkRate { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DimIconsAbove { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DimIconsBelow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> DistanceFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior EnemyBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeInTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FadeOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior FriendlyBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior FriendlyGadgetBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint HealthBarBgLineWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HealthBarBgOpacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint HealthBarLineWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int HealthBarVerticalOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HealthBarWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HudElementLookAtRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IconMinScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint IconScalingStartDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint IconScalingStopDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IconSpacingMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	IUINametagBehavior ImportantEnemyBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior ImportantFriendlyBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LookAtObjectRadiusMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	float MapIconMaxHeightThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float MapIconMaxScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float MapIconMinHeightThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	float MapIconMinOpacity { get; set; }
	/// <summary>In Warsaw.</summary>
	float MapIconMinScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinObjectLookAtRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> NameFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior NeutralBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PotentialTargetOpacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RepairDirectionOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RepairIconScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ScaleUpIconsAbove { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpottedBlinkRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior SpottedEnemyBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpottedMinAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IUINametagBehavior SquadBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int VerticalDistanceOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int VerticalNameOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VerticalSoldierOffset { get; set; }
}
