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
	/// JuegoStepRef_Marking, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_Marking :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_Marking' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Urgency: 1.0, GamePadState: { Id: 0, CameraHeading: 0, ButtonState: 0, LeftStick: { AxisX: 0, AxisY: 0 }, RightStick: { AxisX: 0, AxisY: 0 }, RightTrigger: 0, LeftTrigger: 0 }, ShouldOverrideUrgency: false, IsPressing: false, IsNormalHintPriority: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_Marking Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
