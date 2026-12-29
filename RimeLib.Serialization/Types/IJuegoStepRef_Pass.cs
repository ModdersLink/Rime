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
	/// JuegoStepRef_Pass, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_Pass :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_Pass' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { ReceiverId: { Index: -1, Team: -2, IsStaff: false }, PassType: 1, ShotAssistantType: 2, KickAngle: 0.0, KickPower: 0.0, Urgency: 1.0, FieldFlagChanged0: 0, ShouldOverrideUrgency: false, CreatePassReceiver: false, IsNormalHintPriority: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_Pass Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
