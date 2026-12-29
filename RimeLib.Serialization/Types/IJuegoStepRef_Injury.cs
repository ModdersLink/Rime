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
	/// JuegoStepRef_Injury, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_Injury :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_Injury' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Urgency: 1.0, InjuryNameMenuIndex: 0, InjurySeverity: 0, InjuryDetailedType: 0, ShouldOverrideUrgency: false, IsNormalHintPriority: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_Injury Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
