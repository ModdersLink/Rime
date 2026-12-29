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
	/// ControllableMonitoringFlowEngram, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IControllableMonitoringFlowEngram :
		ISnapshotEngram
	{
		/// <remarks>
		/// MonitoringInstances: 'ControllableMonitoringInstanceData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IControllableMonitoringInstanceData> MonitoringInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
