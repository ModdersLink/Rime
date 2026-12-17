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

/// <summary>GameInteractionEntityData, in Havana, Venice, Warsaw.</summary>
public interface IGameInteractionEntityData : IInteractionEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowFromVehicle { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowInterruption { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowUseInWater { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	BlinkType Blink { get; set; }
	float CapturepointVerticalOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> ConsumablesDisabling { get; set; }
	float DelayBetweenUses { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawInteractionProgress { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawInteractionSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnemyInteractionEnabled { get; set; }
	string EnemyTextSid { get; set; }
	/// <summary>In Havana.</summary>
	bool FilterOcclusionTest { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceSnap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FriendlyInteractionEnabled { get; set; }
	string FriendlyTextSid { get; set; }
	/// <summary>In Havana.</summary>
	float GamepadHoldToInteractTime { get; set; }
	/// <summary>In Havana.</summary>
	bool HideHintIfZooming { get; set; }
	/// <summary>In Havana.</summary>
	float HoldTimeout { get; set; }
	float HoldToInteractTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIWorldIconBehavior> IconBehavior { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	string InteractingSid { get; set; }
	InteractionEntityType InteractionEntityType { get; set; }
	/// <summary>In Havana.</summary>
	string InteractionKey { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 InteractionPixelOffset { get; set; }
	string InteractionSid { get; set; }
	float InteractionVerticalOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool InterruptOnDeath { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> LicensesNeeded { get; set; }
	/// <summary>In Havana.</summary>
	int MaxPlayersHelping { get; set; }
	/// <summary>In Havana.</summary>
	float MinHoldToInteractTime { get; set; }
	string NameSid { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 OffsetFromCenter { get; set; }
	/// <summary>In Havana.</summary>
	bool OnlyAllowOneInteractionAtATime { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 SatelliteMapIconPixelOffset { get; set; }
	bool ShowAsCapturePoint { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowHintIfOccluded { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowTimeLeftToInteract { get; set; }
	bool ShrinkSnap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TeamId SpectatorTeamId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TacticalRadius { get; set; }
	TeamId TeamId { get; set; }
	/// <summary>In Havana.</summary>
	float TimeLeftToInteract { get; set; }
	/// <summary>In Havana.</summary>
	float TimeLeftToInteractOrderVerticalOffset { get; set; }
	/// <summary>In Havana.</summary>
	float TimeLeftToInteractOrderVerticalOffset_Interacting { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 TimeLeftToInteractScreenOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 TimeLeftToInteractScreenOffset_Interacting { get; set; }
	/// <summary>In Havana.</summary>
	TeamId UIOwnerTeamId { get; set; }
	/// <summary>In Havana.</summary>
	bool UseHighPrecisionTransformGhosting { get; set; }
	/// <summary>In Havana.</summary>
	bool UseScreenSpace { get; set; }
	/// <summary>In Havana.</summary>
	bool UseUIOwnerTeamId { get; set; }
}
