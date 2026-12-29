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
	/// ActionExec_RunAntTagTimelineData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IActionExec_RunAntTagTimelineData :
		IActionExecData
	{
		/// <remarks>
		/// ActionSlaves: 'SynchedActionSlave[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ISynchedActionSlave> ActionSlaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnExecStoppedDelegate: 'RunAntTagTimelineDelegate' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		RunAntTagTimelineDelegate OnExecStoppedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnExecStartedDelegate: 'RunAntTagTimelineDelegate' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		RunAntTagTimelineDelegate OnExecStartedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildExec: 'ActionExec_RunTimelineData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IActionExec_RunTimelineData? ChildExec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
