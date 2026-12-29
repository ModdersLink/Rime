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
	/// ExecutionTrigger_SendAttemptIgnored, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 26 in Madden25, 27 in Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_SendAttemptIgnored :
		IExecutionTrigger
	{
		/// <remarks>
		/// FailureOptionData: 'FailureOption' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { FailureFeedback: "", FailurePriority: 1 } in Madden25, Madden26.<br/>
		/// </remarks>
		IFailureOption FailureOptionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
