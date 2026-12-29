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
	/// BTRequestReinforcementsNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTRequestReinforcementsNode :
		IBTTaskNode
	{
		/// <summary>
		/// The type of BTRequestReinforcementsNode.RequestPosition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardVarBindingData: 'BTBlackboardVarBindingData' from Glacier.<br/>
		/// IBlackboardBoundVariable: 'BlackboardBoundVariable' from Kingston.<br/>
		/// </remarks>
		public union RequestPositionUnion(IBTBlackboardVarBindingData, IBlackboardBoundVariable);

		/// <remarks>
		/// RequestPosition: 'BTBlackboardVarBindingData' in Glacier, 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } } in Glacier, { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		RequestPositionUnion RequestPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Criteria: 'ReinforcementsCriteriaData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IReinforcementsCriteriaData? Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
