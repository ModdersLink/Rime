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
	/// ExecutionTrigger_EndScenarioLoadNextOnSuccess, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 7 in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_EndScenarioLoadNextOnSuccess :
		IExecutionTrigger
	{
		/// <remarks>
		/// ScenarioAsset: 'MiniGameScenario' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMiniGameScenario? ScenarioAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
