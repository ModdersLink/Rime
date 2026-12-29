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
	/// JuegoStepRef_MoveToPosAndFace, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_MoveToPosAndFace :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_MoveToPosAndFace' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, Urgency: 1.0, GamePadState: { Id: 0, CameraHeading: 0, ButtonState: 0, LeftStick: { AxisX: 0, AxisY: 0 }, RightStick: { AxisX: 0, AxisY: 0 }, RightTrigger: 0, LeftTrigger: 0 }, AllowDribble: false, ShouldOverrideUrgency: false, IsNormalHintPriority: false, StopAtTarget: true, FaceBall: false, AllowBlocks: false, ForceLookAtDestination: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_MoveToPosAndFace Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
