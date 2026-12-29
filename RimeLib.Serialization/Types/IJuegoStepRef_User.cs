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
	/// JuegoStepRef_User, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_User :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_User' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { UserId: { Id: 0 }, PlayerSwitchAssistantType: 0, RightStickSwitchingType: 0, DefendingSwitchingType: 0, JuegoPadConfigType: 0, SwitchingSidePreferenceType: 0, Urgency: 1.0, PlayerSwitchType: 0, JuegoSwitchType: 0, ShotAssistantType: 0, FieldFlagChanged0: 0, IsNormalHintPriority: false, ShouldOverrideUrgency: false, ShowIndicator: true } in FC26.<br/>
		/// </remarks>
		IJuegoStep_User Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Urgency: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1.0 in FC26.<br/>
		/// </remarks>
		float Urgency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNormalHintPriority: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool IsNormalHintPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldOverrideUrgency: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool ShouldOverrideUrgency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
