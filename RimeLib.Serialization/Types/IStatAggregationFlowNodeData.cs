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
	/// StatAggregationFlowNodeData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IStatAggregationFlowNodeData :
		IAbstractStatAggregationFlowNodeData
	{
		/// <remarks>
		/// ChildNodes: 'StatAggregationFlowNodeData[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IStatAggregationFlowNodeData?> ChildNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Axiom: 'StatAxiom' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { EventIndex: -1, Filters: null, OutputValues: null } in Casablanca, { Filters: null, OutputValues: null, StatValueOperator: 0, EventIndex: -1 } in Kingston.<br/>
		/// </remarks>
		IStatAxiom Axiom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputValuesOperator: 'StatParameterOperator' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		StatParameterOperator OutputValuesOperator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatValueOperator: 'StatAggregationOperator' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		StatAggregationOperator StatValueOperator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetStatKeys: 'CString[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<string> TargetStatKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
