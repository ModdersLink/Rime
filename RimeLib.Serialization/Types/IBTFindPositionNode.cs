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
	/// BTFindPositionNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTFindPositionNode :
		IBTTaskNode
	{
		/// <summary>
		/// The type of BTFindPositionNode.PositionToWrite, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardVarBindingData: 'BTBlackboardVarBindingData' from Glacier.<br/>
		/// IBlackboardBoundVariable: 'BlackboardBoundVariable' from Kingston.<br/>
		/// </remarks>
		public union PositionToWriteUnion(IBTBlackboardVarBindingData, IBlackboardBoundVariable);

		/// <remarks>
		/// PositionToWrite: 'BTBlackboardVarBindingData' in Glacier, 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } } in Glacier, { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		PositionToWriteUnion PositionToWrite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionQuery: 'PositionQuery' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IPositionQuery? PositionQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reference1: 'BTBlackboardValueData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData Reference1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionType: 'BTBlackboardValueData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData PositionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reference2: 'BTBlackboardValueData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData Reference2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionValidationData: 'PositionValidationData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IPositionValidationData? PositionValidationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavMeshLayerOverride: 'PathfindingLayer' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		PathfindingLayer NavMeshLayerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnbookPositionOnValidationFailure: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool UnbookPositionOnValidationFailure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNavMeshLayerOverride: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseNavMeshLayerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
