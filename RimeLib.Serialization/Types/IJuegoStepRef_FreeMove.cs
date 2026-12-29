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
	/// JuegoStepRef_FreeMove, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_FreeMove :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_FreeMove' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { ForceLookAtActorId: { Index: -1, Team: -2, IsStaff: false }, Urgency: 1.0, GamePadState: { Id: 0, CameraHeading: 0, ButtonState: 0, LeftStick: { AxisX: 0, AxisY: 0 }, RightStick: { AxisX: 0, AxisY: 0 }, RightTrigger: 0, LeftTrigger: 0 }, FieldFlagChanged0: 0, IsNormalHintPriority: false, ShouldOverrideUrgency: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_FreeMove Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
