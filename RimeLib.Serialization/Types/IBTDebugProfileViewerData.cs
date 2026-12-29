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
	/// BTDebugProfileViewerData, declared in Beyond, Morrison, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison, PVZGW3.<br/>
	/// </remarks>
	public interface IBTDebugProfileViewerData :
		IDataContainer
	{
		/// <remarks>
		/// TraceData: 'BTTraceData' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// Default: { Id: 0, Nodes: null, DidEvaluate: false } in Beyond, Morrison, { Nodes: null, DidEvaluate: false } in PVZGW3.<br/>
		/// </remarks>
		IBTTraceData TraceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Nodes: 'BTDebugProfileTreeNode[]' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IBTDebugProfileTreeNode?> Nodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Root: 'BTDebugProfileTreeNode' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IBTDebugProfileTreeNode? Root
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
