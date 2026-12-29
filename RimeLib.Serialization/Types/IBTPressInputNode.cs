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
	/// BTPressInputNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTPressInputNode :
		IBTTaskNode
	{
		/// <remarks>
		/// InputAction: 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 899534898 in Glacier, Kingston.<br/>
		/// </remarks>
		EntryInputAction InputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PressDuration: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.2 in Glacier, Kingston.<br/>
		/// </remarks>
		float PressDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionReference: 'BTBlackboardValueData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData InputActionReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PressDurationReference: 'BTBlackboardValueData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		IBTBlackboardValueData PressDurationReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
