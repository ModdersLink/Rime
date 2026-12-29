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
	/// DiceUIFlowSubgraphNode, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceUIFlowSubgraphNode :
		IDiceUIFlowGroupNode
	{
		/// <remarks>
		/// DefaultInitialState: 'DiceUIFlowNavigationStateRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DebugName: "", GraphKey: { Key: 0 }, NodeKey: { Key: 0 } } in Glacier.<br/>
		/// </remarks>
		IDiceUIFlowNavigationStateRef DefaultInitialState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'DiceUIFlowGraphAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceUIFlowGraphAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
