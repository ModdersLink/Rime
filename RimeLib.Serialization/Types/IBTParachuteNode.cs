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
	/// BTParachuteNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTParachuteNode :
		IBTNodeDataWithChildren
	{
		/// <summary>
		/// The type of BTParachuteNode.LandingPosition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// IBlackboardBoundVariable: 'BlackboardBoundVariable' from Kingston.<br/>
		/// </remarks>
		public union LandingPositionUnion(IBTBlackboardValueData, IBlackboardBoundVariable);

		/// <summary>
		/// The type of BTParachuteNode.MinHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// I_type_0x8598131b: '_type_0x8598131b' from Kingston.<br/>
		/// </remarks>
		public union MinHeightUnion(IBTBlackboardValueData, I_type_0x8598131b);

		/// <summary>
		/// The type of BTParachuteNode.MaxHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// I_type_0x8598131b: '_type_0x8598131b' from Kingston.<br/>
		/// </remarks>
		public union MaxHeightUnion(IBTBlackboardValueData, I_type_0x8598131b);

		/// <remarks>
		/// LandingPosition: 'BTBlackboardValueData' in Glacier, 'BlackboardBoundVariable' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 } in Kingston.<br/>
		/// </remarks>
		LandingPositionUnion LandingPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHeight: 'BTBlackboardValueData' in Glacier, '_type_0x8598131b' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, Value: 10.0 } in Kingston.<br/>
		/// </remarks>
		MinHeightUnion MinHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeight: 'BTBlackboardValueData' in Glacier, '_type_0x8598131b' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, Value: 100.0 } in Kingston.<br/>
		/// </remarks>
		MaxHeightUnion MaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployDelay: 'AIFloatRange' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Max: 0.0, Min: 0.0 } in Glacier, { Min: 0.0, Max: 0.0 } in Kingston.<br/>
		/// </remarks>
		IAIFloatRange DeployDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
