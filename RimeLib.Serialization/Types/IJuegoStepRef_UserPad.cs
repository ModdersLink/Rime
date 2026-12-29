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
	/// JuegoStepRef_UserPad, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_UserPad :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_UserPad' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { PlayerSwitchType: 0, PlayerSwitchAssistantType: 0, DefendingSwitchingType: 0, SwitchingSidePreferenceType: 0, JuegoPadConfigType: 0, Urgency: 1.0, JuegoSwitchType: 0, ShotAssistantType: 0, RightStickSwitchingType: 0, InputContainer: { StateA: { Id: 0, CameraHeading: 0, ButtonState: 0, LeftStick: { AxisX: 0, AxisY: 0 }, RightStick: { AxisX: 0, AxisY: 0 }, RightTrigger: 0, LeftTrigger: 0 }, StateB: { Id: 0, CameraHeading: 0, ButtonState: 0, LeftStick: { AxisX: 0, AxisY: 0 }, RightStick: { AxisX: 0, AxisY: 0 }, RightTrigger: 0, LeftTrigger: 0 } }, IsNormalHintPriority: false, ShowIndicator: true, ShouldOverrideUrgency: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_UserPad Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
