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
	/// BTCheckTacticalObjectiveNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTCheckTacticalObjectiveNode :
		IBTCheckNodeBase
	{
		/// <summary>
		/// The type of BTCheckTacticalObjectiveNode.ObjectivePosition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardVarBindingData: 'BTBlackboardVarBindingData' from Glacier.<br/>
		/// IBlackboardBoundVariable: 'BlackboardBoundVariable' from Kingston.<br/>
		/// </remarks>
		public union ObjectivePositionUnion(IBTBlackboardVarBindingData, IBlackboardBoundVariable);

		/// <summary>
		/// The type of BTCheckTacticalObjectiveNode.ObjectiveHeightAboveTerrain, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// IBlackboardBoundVariable: 'BlackboardBoundVariable' from Kingston.<br/>
		/// </remarks>
		public union ObjectiveHeightAboveTerrainUnion(IBTBlackboardValueData, IBlackboardBoundVariable);

		/// <remarks>
		/// ObjectivePosition: 'BTBlackboardVarBindingData' in Glacier, 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } } in Glacier, { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		ObjectivePositionUnion ObjectivePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticType: 'TacticalObjectiveType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TacticalObjectiveType TacticType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumPriority: 'ObjectivePriority' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		ObjectivePriority MinimumPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveHeightAboveTerrain: 'BTBlackboardValueData' in Glacier, 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		ObjectiveHeightAboveTerrainUnion ObjectiveHeightAboveTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnObjectiveChange: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ResetOnObjectiveChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
