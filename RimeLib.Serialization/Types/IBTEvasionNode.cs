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
	/// BTEvasionNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTEvasionNode :
		IBTNodeDataWithChildren
	{
		/// <summary>
		/// The type of BTEvasionNode.EvasionGoalPos, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardVarBindingData: 'BTBlackboardVarBindingData' from Glacier.<br/>
		/// IBlackboardBoundVariable: 'BlackboardBoundVariable' from Kingston.<br/>
		/// </remarks>
		public union EvasionGoalPosUnion(IBTBlackboardVarBindingData, IBlackboardBoundVariable);

		/// <remarks>
		/// EvasionGoalPos: 'BTBlackboardVarBindingData' in Glacier, 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } } in Glacier, { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		EvasionGoalPosUnion EvasionGoalPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
