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
	/// BTFilterNode, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 4 in Beyond, Contact, Morrison, PVZGW2, PVZGW3, 6 in FC25, FC26, Glacier, Madden25, Madden26, PVZGW1, 5 in Kingston, NFS12.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBTFilterNode :
		IBTNodeDataWithChildren,
		IBTConditionalNode
	{
		/// <summary>
		/// The type of BTFilterNode.Eval, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTEvalFunc?: 'BTEvalFunc' from Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// IConditionDelegateContainer?: 'ConditionDelegateContainer' from FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		public union EvalUnion(IBTEvalFunc?, IConditionDelegateContainer?);

		/// <remarks>
		/// Eval: 'BTEvalFunc' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW2, PVZGW3, 'ConditionDelegateContainer' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		new EvalUnion Eval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvalOnResume: 'Boolean' in Beyond, Contact, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, FC25, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool EvalOnResume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
