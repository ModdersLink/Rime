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
	/// JuegoStepRef_MoveToPropAndFace, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_MoveToPropAndFace :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_MoveToPropAndFace' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Position: { x: 0.0, y: 0.0, z: 0.0 }, PropId: "00000000-0000-0000-0000-000000000000", PropIndex: -1, Urgency: 1.0, GamePadState: { Id: 0, CameraHeading: 0, ButtonState: 0, LeftStick: { AxisX: 0, AxisY: 0 }, RightStick: { AxisX: 0, AxisY: 0 }, RightTrigger: 0, LeftTrigger: 0 }, AllowDribble: false, AllowBlocks: false, ShouldOverrideUrgency: false, FaceBall: false, IsNormalHintPriority: false, StopAtTarget: true, ForceLookAtDestination: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_MoveToPropAndFace Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
