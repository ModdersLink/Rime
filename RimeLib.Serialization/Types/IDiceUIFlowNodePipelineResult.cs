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
	/// DiceUIFlowNodePipelineResult, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IDiceUIFlowNodePipelineResult
	{
		/// <remarks>
		/// ConsumedEvents: 'DiceEventInterfaceMember[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceEventInterfaceMember> ConsumedEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeKey: 'DiceUIFlowNodeKey' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Key: 0 } in Kingston.<br/>
		/// </remarks>
		IDiceUIFlowNodeKey NodeKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateKey: 'DiceUIStateKey' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Key: 0 } in Kingston.<br/>
		/// </remarks>
		IDiceUIStateKey StateKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
