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
	/// JuegoStepRef_GkSave, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_GkSave :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_GkSave' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { MoveIntensity: 0.0, SaveDirection: 0.0, Urgency: 1.0, SaveIntensity: 0.0, MoveDirection: 0.0, SaveSubTypeBM: 65535, ShouldOverrideUrgency: false, IsNormalHintPriority: false, SaveTypeBM: 255 } in FC26.<br/>
		/// </remarks>
		IJuegoStep_GkSave Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
