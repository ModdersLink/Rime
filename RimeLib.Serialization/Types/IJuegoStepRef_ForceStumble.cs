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
	/// JuegoStepRef_ForceStumble, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_ForceStumble :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_ForceStumble' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Urgency: 1.0, IsNormalHintPriority: false, ShouldOverrideUrgency: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_ForceStumble Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
