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
	/// JuegoStepRef_Shot, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_Shot :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_Shot' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { ShotAssistantType: 2, ShotType: 1, KickAngle: 0.0, Urgency: 1.0, KickPower: 0.0, IsNormalHintPriority: false, ShouldOverrideUrgency: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_Shot Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
