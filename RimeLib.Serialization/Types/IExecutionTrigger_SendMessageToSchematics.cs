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
	/// ExecutionTrigger_SendMessageToSchematics, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ExecutionTrigger.ExecutionTriggerType: 28 in Madden25, 29 in Madden26.<br/>
	/// </remarks>
	public interface IExecutionTrigger_SendMessageToSchematics :
		IExecutionTrigger
	{
		/// <remarks>
		/// InterfaceIdSelector: 'MiniGameSchematicsInterfaceIdSelector' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IMiniGameSchematicsInterfaceIdSelector? InterfaceIdSelector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
