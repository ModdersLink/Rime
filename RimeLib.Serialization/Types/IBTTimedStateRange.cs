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
	/// BTTimedStateRange, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBTTimedStateRange :
		IDataContainer
	{
		/// <summary>
		/// The type of BTTimedStateRange.Max, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// I_type_0x8598131b: '_type_0x8598131b' from Kingston.<br/>
		/// </remarks>
		public union MaxUnion(IBTBlackboardValueData, I_type_0x8598131b);

		/// <summary>
		/// The type of BTTimedStateRange.Time, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// I_type_0x8598131b: '_type_0x8598131b' from Kingston.<br/>
		/// </remarks>
		public union TimeUnion(IBTBlackboardValueData, I_type_0x8598131b);

		/// <summary>
		/// The type of BTTimedStateRange.Min, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// I_type_0x8598131b: '_type_0x8598131b' from Kingston.<br/>
		/// </remarks>
		public union MinUnion(IBTBlackboardValueData, I_type_0x8598131b);

		/// <remarks>
		/// Max: 'BTBlackboardValueData' in Glacier, '_type_0x8598131b' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, Value: 0.0 } in Kingston.<br/>
		/// </remarks>
		MaxUnion Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'BTBlackboardValueData' in Glacier, '_type_0x8598131b' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, Value: 0.0 } in Kingston.<br/>
		/// </remarks>
		TimeUnion Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Min: 'BTBlackboardValueData' in Glacier, '_type_0x8598131b' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, { Variable: { BoundType: null, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableNameHash: 0, Offset: 0 }, Value: 0.0 } in Kingston.<br/>
		/// </remarks>
		MinUnion Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
