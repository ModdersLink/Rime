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
	/// BTWrapperNode, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// Default of BTNodeData.NodeType: 5 in Beyond, Contact, Morrison, PVZGW2, PVZGW3, 7 in FC25, FC26, Glacier, Madden25, Madden26, PVZGW1, 6 in Kingston, NFS12.<br/>
	/// </remarks>
	public interface IBTWrapperNode :
		IBTNodeDataWithChildren
	{
		/// <summary>
		/// The type of BTWrapperNode.ReturnValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// EReturnValue: 'EReturnValue' from Beyond, Contact, Kingston, Morrison, PVZGW2, PVZGW3.<br/>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union ReturnValueUnion(EReturnValue, IBTBlackboardValueData);

		/// <remarks>
		/// ReturnValue: 'EReturnValue' in Beyond, Contact, Kingston, Morrison, PVZGW2, PVZGW3, 'BTBlackboardValueData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Kingston, Morrison, PVZGW2, PVZGW3, none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: 1 in Beyond, Contact, Kingston, Morrison, PVZGW2, PVZGW3, { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in FC25, FC26, Madden25, Madden26, { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier.<br/>
		/// </remarks>
		ReturnValueUnion ReturnValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnTrue: 'Boolean' in DAI, NFS12, PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, NFS12, PVZGW1.<br/>
		/// Default: true in DAI, NFS12, PVZGW1.<br/>
		/// </remarks>
		bool ReturnTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
