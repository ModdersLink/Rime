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
	/// DiceUIFlowTriggerEventEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceUIFlowTriggerEventEntityData :
		IEntityData
	{
		/// <remarks>
		/// Event: 'DiceUIFlowEventRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { GraphEventId: "", GraphKey: { Key: 0 }, EventType: 3 } in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUIFlowEventRef Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventParameters: 'DiceEventInterfaceParameter[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDiceEventInterfaceParameter> EventParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Graph: 'DiceUIFlowGraphAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUIFlowGraphAsset? Graph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
