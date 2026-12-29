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
	/// BTWhileNode, declared in DAI, NFS12, PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, NFS12, PVZGW1.<br/>
	/// Default of BTNodeData.NodeType: 3 in NFS12, 4 in PVZGW1.<br/>
	/// </remarks>
	public interface IBTWhileNode :
		IBTNodeDataWithChildren,
		IBTConditionalNode
	{
		/// <remarks>
		/// Eval: 'BTEvalFunc' in DAI, NFS12.<br/>
		/// Flags: none in DAI, NFS12.<br/>
		/// </remarks>
		new IBTEvalFunc? Eval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnTrue: 'Boolean' in DAI, NFS12, PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, NFS12, PVZGW1.<br/>
		/// Default: true in DAI, NFS12, PVZGW1.<br/>
		/// </remarks>
		bool ReturnTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
