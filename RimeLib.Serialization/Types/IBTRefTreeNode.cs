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
	/// BTRefTreeNode, declared in Beyond, Contact, DAI, FC25, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 10 in Beyond, Contact, Morrison, NFS12, PVZGW2, PVZGW3, 13 in FC25, Madden25, 12 in Kingston, 11 in PVZGW1.<br/>
	/// </remarks>
	public interface IBTRefTreeNode :
		IBTNodeData
	{
		/// <summary>
		/// The type of BTRefTreeNode.SubTree, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBehaviorTreeData?: 'BehaviorTreeData' from Beyond, Contact, DAI, FC25, Kingston, Madden25, Morrison, PVZGW2, PVZGW3.<br/>
		/// IBehaviourTreeData?: 'BehaviourTreeData' from NFS12, PVZGW1.<br/>
		/// </remarks>
		public union SubTreeUnion(IBehaviorTreeData?, IBehaviourTreeData?);

		/// <remarks>
		/// SubTree: 'BehaviorTreeData' in Beyond, Contact, DAI, FC25, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, 'BehaviourTreeData' in NFS12, PVZGW1.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		SubTreeUnion SubTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Template: 'TemplateAsset' in Beyond, FC25, Kingston, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, FC25, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		ITemplateAsset? Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
