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
	/// GamePadState, declared in Dingo.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo.<br/>
	/// </remarks>
	public interface IGamePadState
	{
		/// <remarks>
		/// deltaLtRt: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float deltaLtRt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftStick: 'GamepadStickState' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { State: 0, _field_0xb67a137e: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, _field_0x4c61a202: 0, _field_0xbc5f3fe9: 0, _field_0xbc3d002d: 0.0, _field_0xce4775bf: 0.0, _field_0x6afd5d06: false, _field_0x460ab49d: false } in Dingo.<br/>
		/// </remarks>
		IGamepadStickState LeftStick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightStick: 'GamepadStickState' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { State: 0, _field_0xb67a137e: false, MirrorAnalog: false, MinAngle: 0.0, MaxAngle: 0.0, _field_0x4c61a202: 0, _field_0xbc5f3fe9: 0, _field_0xbc3d002d: 0.0, _field_0xce4775bf: 0.0, _field_0x6afd5d06: false, _field_0x460ab49d: false } in Dingo.<br/>
		/// </remarks>
		IGamepadStickState RightStick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftTrigger: 'GamepadTriggerState' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { State: 0, MinRange: 0.0, MaxRange: 0.0 } in Dingo.<br/>
		/// </remarks>
		IGamepadTriggerState LeftTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightTrigger: 'GamepadTriggerState' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { State: 0, MinRange: 0.0, MaxRange: 0.0 } in Dingo.<br/>
		/// </remarks>
		IGamepadTriggerState RightTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hold: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint Hold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Press: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint Press
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
