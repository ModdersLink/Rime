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
	/// BTDebugProfileTreeNode, declared in Beyond, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBTDebugProfileTreeNode :
		IDataContainer
	{
		/// <remarks>
		/// NodeTraceData: 'BTNodeTraceData' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// Default: { NodeText: "", PartitionGuid: "00000000-0000-0000-0000-000000000000", TreeDepth: 0, NodeType: 0, FirstChildIndex: -1, FirstSiblingIndex: -1, ReturnValue: 0, DidEvaluate: false, IsEnabled: false } in Beyond, { NodeText: "", PartitionGuid: "00000000-0000-0000-0000-000000000000", NodeType: 0, FirstChildIndex: -1, FirstSiblingIndex: -1, ReturnValue: 0, TreeDepth: 0, DidEvaluate: false, IsEnabled: false } in Morrison, { PartitionGuid: "00000000-0000-0000-0000-000000000000", FirstSiblingIndex: -1, NodeType: 0, FirstChildIndex: -1, NodeText: "", ReturnValue: 0, DidEvaluate: false, IsEnabled: false } in PVZGW3.<br/>
		/// </remarks>
		IBTNodeTraceData NodeTraceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'BTDebugProfileTreeNode[]' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IBTDebugProfileTreeNode?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeEvalText: 'CString' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: "" in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		string NodeEvalText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeTraceDataIndex: 'Int32' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, PVZGW3.<br/>
		/// Default: 0 in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		int NodeTraceDataIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
