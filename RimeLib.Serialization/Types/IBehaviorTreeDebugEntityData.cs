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
	/// BehaviorTreeDebugEntityData, declared in FC25, Kingston, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Kingston, Madden25.<br/>
	/// </remarks>
	public interface IBehaviorTreeDebugEntityData :
		IEntityData
	{
		/// <remarks>
		/// blackboard: 'BlackboardData' in FC25, Madden25.<br/>
		/// Flags: none in FC25, Madden25.<br/>
		/// </remarks>
		IBlackboardData blackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehaviorTrees: 'AssignmentMapping[]' in FC25, Kingston, Madden25.<br/>
		/// Flags: none in FC25, Kingston, Madden25.<br/>
		/// </remarks>
		IList<IAssignmentMapping?> BehaviorTrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blackboard: 'behaviorTreeBlackboard' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IbehaviorTreeBlackboard? Blackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
