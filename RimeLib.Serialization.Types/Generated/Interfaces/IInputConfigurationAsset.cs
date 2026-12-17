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

/// <summary>InputConfigurationAsset, in Havana, Venice, Warsaw.</summary>
public interface IInputConfigurationAsset : IAsset
{
	IList<InputConceptIdentifiers> DefaultExclusiveInputConcepts { get; set; }
	CtrRef<IEntryInputActionMapsData> DefaultInputConceptDefinition { get; set; }
	bool DisableCrawlingWhileFiring { get; set; }
	bool DisableCrawlingWhileReloading { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableCrouch { get; set; }
	bool DisableFiringWhileDeployingBipod { get; set; }
	bool DisableFiringWhileJumping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableProne { get; set; }
	bool DisableSprintingWhileReloading { get; set; }
	bool EnableSprintToCrouchTransition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnterVehicleHoldTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEntryInputActionBindingsData> EntryInputActionBindings { get; set; }
	bool InputCurvesEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int PickupInteractionActionKeyboard { get; set; }
	bool ProneToStandOnJump { get; set; }
	float SprintReleaseTime { get; set; }
	bool StandAutomaticallyIfSprinting { get; set; }
	bool StopSprintingWhenReleasingSprint { get; set; }
	bool StopSprintingWhenReleasingThrottle { get; set; }
	float ThrottleInputRequiredForSprint { get; set; }
	List<IEditableActionMap> UserConfigurableActionMaps { get; set; }
	bool VehicleBoostIsToggle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleBoostIsToggleMinInput { get; set; }
	bool WaitForSprintReleaseBeforeSprintAgain { get; set; }
}
