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
	/// StatAggregationFlowData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IStatAggregationFlowData :
		ITreeBase,
		IDiceTreeBase
	{
		/// <remarks>
		/// RootNodes: 'StatAggregationFlowNodeData[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IStatAggregationFlowNodeData?> RootNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
