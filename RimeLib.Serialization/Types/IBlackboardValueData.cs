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
	/// BlackboardValueData, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBlackboardValueData
	{
		/// <remarks>
		/// Vec3Value: 'Vec3' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25, Madden26, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 Vec3Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variable: 'BlackboardVariableBindingData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 } in FC25, FC26, Madden25, Madden26, { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 } in Glacier.<br/>
		/// </remarks>
		IBlackboardVariableBindingData Variable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataValue: 'BoxedValueRef' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		BoxedValueRef DataValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataType: 'TypeInfoRef' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in FC25, FC26, Madden25, Madden26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		ITypeInfoRef DataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumName: 'BoxedValueRef' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		BoxedValueRef EnumName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntValue: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int IntValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatValue: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float FloatValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableType: 'BlackboardVariableType' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25, AlwaysPersist | Blittable | Exposed in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardVariableType VariableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumValue: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int EnumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isBound: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool isBound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolValue: 'Boolean' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		bool BoolValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
