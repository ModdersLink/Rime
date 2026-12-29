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
	/// BehaviorTreeData, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBehaviorTreeData :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of BehaviorTreeData.LocalBlackboards, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBlackboardData&gt;: 'BlackboardData[]' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// IList&lt;IbehaviorTreeBlackboard?&gt;: 'behaviorTreeBlackboard[]' from Kingston.<br/>
		/// </remarks>
		public union LocalBlackboardsUnion(IList<IBlackboardData>, IList<IbehaviorTreeBlackboard?>);

		/// <remarks>
		/// Root: 'BTNodeData' in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBTNodeData? Root
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedBlackboards: 'BlackboardData[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IBlackboardData> SharedBlackboards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalBlackboards: 'BlackboardData[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IBlackboardData> GlobalBlackboards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Nodes: 'BTNodeData[]' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IBTNodeData?> Nodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalBlackboards: 'BlackboardData[]' in FC25, FC26, Glacier, Madden25, Madden26, 'behaviorTreeBlackboard[]' in Kingston.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		LocalBlackboardsUnion LocalBlackboards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantiateDisabledNodes: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool InstantiateDisabledNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalBlackboardDescriptor: 'behaviorTreeBlackboardDescriptor' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { _field_0xa25e313f: { Asset: null, TypeInfo: null }, Variables: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", IsGlobal: false } in Kingston.<br/>
		/// </remarks>
		IbehaviorTreeBlackboardDescriptor LocalBlackboardDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalBlackboardDescriptor: 'behaviorTreeBlackboardDescriptor' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { _field_0xa25e313f: { Asset: null, TypeInfo: null }, Variables: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", IsGlobal: false } in Kingston.<br/>
		/// </remarks>
		IbehaviorTreeBlackboardDescriptor GlobalBlackboardDescriptor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalBlackboard: 'behaviorTreeBlackboard' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IbehaviorTreeBlackboard? GlobalBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalBlackboard: 'behaviorTreeBlackboard' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IbehaviorTreeBlackboard? LocalBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardDataType: 'BlackboardDataType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Kingston.<br/>
		/// </remarks>
		BlackboardDataType BlackboardDataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
