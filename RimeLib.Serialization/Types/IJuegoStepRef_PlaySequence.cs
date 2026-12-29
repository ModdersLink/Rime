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
	/// JuegoStepRef_PlaySequence, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_PlaySequence :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_PlaySequence' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { SequenceName: "", Urgency: 1.0, ActorIndex: 0, StartTickData: 0, ShouldOverrideUrgency: false, IsMirror: false, IsNormalHintPriority: false, UseClip: false, UseCurrentPos: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_PlaySequence Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
