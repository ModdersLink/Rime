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
	/// CommandChainDispatcherData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ICommandChainDispatcherData :
		IDispatcherBuildInstructions
	{
		/// <remarks>
		/// SimThreadCommandChain: 'DispatcherBuildInstructions' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IDispatcherBuildInstructions? SimThreadCommandChain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreFrameQueue: 'FilterByTypeQueuedDispatcherData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IFilterByTypeQueuedDispatcherData? PreFrameQueue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDispatcher: 'DispatcherBuildInstructions' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IDispatcherBuildInstructions? StartDispatcher
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputThreadCommandChain: 'DispatcherBuildInstructions' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IDispatcherBuildInstructions? InputThreadCommandChain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateLoopQueuedDispatcher: 'QueuedUpdateLoopDispatcherData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IQueuedUpdateLoopDispatcherData? UpdateLoopQueuedDispatcher
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
