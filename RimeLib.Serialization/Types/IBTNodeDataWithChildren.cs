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
	/// BTNodeDataWithChildren, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 3 in Beyond, Contact, Morrison, PVZGW2, PVZGW3, 5 in FC25, FC26, Glacier, Madden25, Madden26, PVZGW1, 4 in Kingston, NFS12.<br/>
	/// </remarks>
	public interface IBTNodeDataWithChildren :
		IBTNodeData
	{
		/// <remarks>
		/// Nodes: 'BTNodeData[]' in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IList<IBTNodeData?> Nodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SingleChild: 'Boolean' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool SingleChild
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
