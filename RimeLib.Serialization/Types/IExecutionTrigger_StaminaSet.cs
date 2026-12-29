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
	/// ExecutionTrigger_StaminaSet, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 33 in Madden25, 35 in Madden26.<br/>
	/// Default of ExecutionTrigger.TriggerTargetType: 1 in Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_StaminaSet :
		IExecutionTrigger
	{
		/// <remarks>
		/// StaminaSetPercent: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float StaminaSetPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
