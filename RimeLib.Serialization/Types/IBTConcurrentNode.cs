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
	/// BTConcurrentNode, declared in Beyond, Contact, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 11 in Beyond, Contact, Morrison, PVZGW2, PVZGW3, 14 in FC25, FC26, Glacier, Madden25, Madden26, 13 in Kingston.<br/>
	/// </remarks>
	public interface IBTConcurrentNode :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// ContinuousExecutionMode: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool ContinuousExecutionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreakOnFirstFail: 'Boolean' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool BreakOnFirstFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
