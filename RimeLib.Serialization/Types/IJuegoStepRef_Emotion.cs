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
	/// JuegoStepRef_Emotion, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoStepRef_Emotion :
		IJuegoStepRef
	{
		/// <remarks>
		/// Data: 'JuegoStep_Emotion' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Urgency: 1.0, TargetId: 0, ThreatLevel: 1.0, InfluenceType: -1, MatchImportance: 1.0, ShouldOverrideUrgency: false, IsNormalHintPriority: false } in FC26.<br/>
		/// </remarks>
		IJuegoStep_Emotion Data
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
