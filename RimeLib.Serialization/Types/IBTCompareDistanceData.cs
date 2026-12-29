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
	/// BTCompareDistanceData, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBTCompareDistanceData :
		IBTNodeDataWithChildren
	{
		/// <remarks>
		/// To: 'BTBlackboardValueData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in FC25, FC26, Madden25, Madden26, { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData To
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Difference: 'BTBlackboardValueData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in FC25, FC26, Madden25, Madden26, { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData Difference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// From: 'BTBlackboardVarBindingData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { VariableBindingData: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 } } in FC25, FC26, Madden25, Madden26, { VariableBindingData: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardVarBindingData From
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Comparison: 'NumericComparison' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		NumericComparison Comparison
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckContinously: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool CheckContinously
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreHeight: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool IgnoreHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
