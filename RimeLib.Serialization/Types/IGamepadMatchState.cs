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
	/// GamepadMatchState, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IGamepadMatchState
	{
		/// <summary>
		/// The type of GamepadMatchState.validState, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGamePadState: 'GamePadState' from Dingo.<br/>
		/// IGamepadState: 'GamepadState' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union validStateUnion(IGamePadState, IGamepadState);

		/// <summary>
		/// The type of GamepadMatchState.invalidStates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGamePadState&gt;: 'GamePadState[]' from Dingo.<br/>
		/// IList&lt;IGamepadState&gt;: 'GamepadState[]' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		public union invalidStatesUnion(IList<IGamePadState>, IList<IGamepadState>);

		/// <remarks>
		/// MinTime: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int MinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTime: 'Int32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		int MaxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// validState: 'GamePadState' in Dingo, 'GamepadState' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { deltaLtRt: 0.0, LeftStick: { State: 0, _field_0xb67a137e: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, _field_0x4c61a202: 0, _field_0xbc5f3fe9: 0, _field_0xbc3d002d: 0.0, _field_0xce4775bf: 0.0, _field_0x6afd5d06: false, _field_0x460ab49d: false }, RightStick: { State: 0, _field_0xb67a137e: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, _field_0x4c61a202: 0, _field_0xbc5f3fe9: 0, _field_0xbc3d002d: 0.0, _field_0xce4775bf: 0.0, _field_0x6afd5d06: false, _field_0x460ab49d: false }, LeftTrigger: { State: 0, MinRange: 0.0, MaxRange: 0.0 }, RightTrigger: { State: 0, MinRange: 0.0, MaxRange: 0.0 }, Hold: 0, Press: 0, Release: 0 } in Dingo, { deltaLtRt: 0.0, LeftStick: { State: 0, CharRelative: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, MinPower: 0, MaxPower: 0, MinAngularV: 0.0, MinRadialV: 0.0, UseVelocityFilter: false, ResetTimerOnReMatch: false }, RightStick: { State: 0, CharRelative: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, MinPower: 0, MaxPower: 0, MinAngularV: 0.0, MinRadialV: 0.0, UseVelocityFilter: false, ResetTimerOnReMatch: false }, LeftTrigger: { State: 0, MinRange: 0.0, MaxRange: 0.0 }, RightTrigger: { State: 0, MinRange: 0.0, MaxRange: 0.0 }, Hold: 0, Press: 0, Release: 0 } in Dingo_1.0.32.5, FC25, FC26, { deltaLtRt: 0.0, LeftStick: { State: 0, CharRelative: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, MinPower: 0, MaxPower: 0, MinAngularV: 0.0, MinRadialV: 0.0, UseVelocityFilter: false }, RightStick: { State: 0, CharRelative: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, MinPower: 0, MaxPower: 0, MinAngularV: 0.0, MinRadialV: 0.0, UseVelocityFilter: false }, LeftTrigger: { State: 0, MinRange: 0.0, MaxRange: 0.0 }, RightTrigger: { State: 0, MinRange: 0.0, MaxRange: 0.0 }, Hold: 0, Press: 0, Release: 0 } in Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		validStateUnion validState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// invalidStates: 'GamePadState[]' in Dingo, 'GamepadState[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		invalidStatesUnion invalidStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// minTime: 'Int32' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int minTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// maxTime: 'Int32' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int maxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
