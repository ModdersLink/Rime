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
	/// BehaviorTreeBlackboardInteractData, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBehaviorTreeBlackboardInteractData :
		IEntityData,
		IBehaviorTreeBaseEntityData
	{
		/// <summary>
		/// The type of BehaviorTreeBlackboardInteractData.BlackboardInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBlackboardData: 'BlackboardData' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// IbehaviorTreeBlackboard?: 'behaviorTreeBlackboard' from Kingston.<br/>
		/// </remarks>
		public union BlackboardInputUnion(IBlackboardData, IbehaviorTreeBlackboard?);

		/// <remarks>
		/// SelectedBlackboard: 'BTNodeBlackboardDataEntry' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Blackboard: null, BlackboardId: 0 } in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IBTNodeBlackboardDataEntry SelectedBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldHashes: 'UInt32[]' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IList<uint> FieldHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorTree: 'BehaviorTreeData' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IBehaviorTreeData? BehaviorTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardInput: 'BlackboardData' in FC25, FC26, Glacier, Madden25, Madden26, 'behaviorTreeBlackboard' in Kingston.<br/>
		/// Flags: none in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardInputUnion BlackboardInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePass: 'BTUpdatePass' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		BTUpdatePass UpdatePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBlackboard: 'BlackboardData' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IBlackboardData OverrideBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideBlackboardId: 'BTreeBlackboardIdEnum' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2147483647 in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		BTreeBlackboardIdEnum OverrideBlackboardId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
