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
	/// ExecutionTrigger_TimerReset, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 37 in Madden25, 39 in Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_TimerReset :
		IExecutionTrigger
	{
		/// <remarks>
		/// TimerType: 'MiniGameTimerTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		MiniGameTimerTypeEnum TimerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
