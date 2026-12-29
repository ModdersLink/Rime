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
	/// BTCheckSquadReinforcementsNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTCheckSquadReinforcementsNode :
		IBTCheckNodeBase
	{
		/// <summary>
		/// The type of BTCheckSquadReinforcementsNode.RequestPosition, which differs between games.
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
		/// TimeInterval: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 20.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float TimeInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreSelf: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool IgnoreSelf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
