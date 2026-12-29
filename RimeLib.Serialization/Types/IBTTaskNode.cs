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
	/// BTTaskNode, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 1 in Beyond, Contact, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, 27 in FC25, FC26, Glacier, Madden25, Madden26, 25 in Kingston.<br/>
	/// </remarks>
	public interface IBTTaskNode :
		IBTNodeData
	{
		/// <remarks>
		/// Task: 'BTTaskFunc' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBTTaskFunc? Task
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blocking: 'Boolean' in Contact, FC25, FC26, Glacier, Kingston, Madden25, Madden26, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, FC25, Kingston, Madden25, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Contact, FC25, FC26, Glacier, Kingston, Madden25, Madden26, PVZGW3.<br/>
		/// </remarks>
		bool Blocking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
