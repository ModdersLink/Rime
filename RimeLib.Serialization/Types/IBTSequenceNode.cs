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
	/// BTSequenceNode, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 9 in Beyond, Contact, Morrison, NFS12, PVZGW2, PVZGW3, 11 in FC25, FC26, Glacier, Madden25, Madden26, 10 in Kingston, PVZGW1.<br/>
	/// </remarks>
	public interface IBTSequenceNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// PreTasks: 'BTTaskFunc[]' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IBTTaskFunc?> PreTasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostTasks: 'BTTaskFunc[]' in Beyond, Morrison, PVZGW3.<br/>
		/// Flags: none in Beyond, Morrison, PVZGW3.<br/>
		/// </remarks>
		IList<IBTTaskFunc?> PostTasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool Blocking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
