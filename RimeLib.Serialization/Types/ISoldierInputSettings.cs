///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SoldierInputSettings, declared in Contact, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ISoldierInputSettings :
		IBaseInputSettings
	{
		/// <summary>
		/// The type of SoldierInputSettings.TogglePoseAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union TogglePoseActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SoldierInputSettings.CrouchAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union CrouchActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SoldierInputSettings.CrouchAndHoldAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston.<br/>
		/// </remarks>
		public union CrouchAndHoldActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SoldierInputSettings.PickupInteractionAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union PickupInteractionActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of SoldierInputSettings.PickupInteractionActionKeyboard, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union PickupInteractionActionKeyboardUnion(int, EntryInputAction);

		/// <remarks>
		/// TogglePoseAction: 'Int32' in Contact, Incom, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 899534898 in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		TogglePoseActionUnion TogglePoseAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchAction: 'Int32' in Contact, Incom, Walrus, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: 899534898 in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		CrouchActionUnion CrouchAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchAndHoldAction: 'Int32' in Contact, Incom, Walrus, 'EntryInputAction' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: 899534898 in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		CrouchAndHoldActionUnion CrouchAndHoldAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupInteractionAction: 'Int32' in Contact, Incom, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1573615674 in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		PickupInteractionActionUnion PickupInteractionAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickupInteractionActionKeyboard: 'Int32' in Contact, Incom, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 899534898 in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		PickupInteractionActionKeyboardUnion PickupInteractionActionKeyboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintReleaseTime: 'Float32' in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float SprintReleaseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleInputRequiredForSprint: 'Float32' in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.5 in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ThrottleInputRequiredForSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringDisablingTransitions: 'PoseTransition[]' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<PoseTransition> FiringDisablingTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterVehicleHoldTime: 'Float32' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: 0.0 in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float EnterVehicleHoldTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneToStandOnJump: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: false in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool ProneToStandOnJump
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandAutomaticallyIfSprinting: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: true in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool StandAutomaticallyIfSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCrouch: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: false in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableCrouch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableProne: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: false in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableProne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCrawlingWhileFiring: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: true in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableCrawlingWhileFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableCrawlingWhileReloading: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: true in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableCrawlingWhileReloading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableFiringWhileDeployingBipod: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: true in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableFiringWhileDeployingBipod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableFiringWhileJumping: 'Boolean' in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableFiringWhileJumping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSprintingWhileReloading: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: false in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableSprintingWhileReloading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableSprintToCrouchTransition: 'Boolean' in Contact, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus.<br/>
		/// Default: false in Contact, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool EnableSprintToCrouchTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopSprintingWhenReleasingThrottle: 'Boolean' in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool StopSprintingWhenReleasingThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopSprintingWhenReleasingSprint: 'Boolean' in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool StopSprintingWhenReleasingSprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForSprintReleaseBeforeSprintAgain: 'Boolean' in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Contact, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool WaitForSprintReleaseBeforeSprintAgain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSprintingWhileFiring: 'Boolean' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: true in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableSprintingWhileFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoubleTapSprintEnabled: 'Boolean' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: true in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DoubleTapSprintEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
