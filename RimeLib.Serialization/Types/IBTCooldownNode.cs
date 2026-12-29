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
	/// BTCooldownNode, declared in FC25, FC26, Glacier, Kingston, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// Default of BTNodeDataWithChildren.SingleChild: true in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
	/// Default of BTNodeData.NodeType: 24 in FC25, FC26, Glacier, Madden25, Madden26, 23 in Kingston.<br/>
	/// </remarks>
	public interface IBTCooldownNode :
		IBTNodeDataWithChildren
	{
		/// <summary>
		/// The type of BTCooldownNode.CooldownStartsOn, which differs between games.
		/// </summary>
		/// <remarks>
		/// StartCondition: 'StartCondition' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// StateChoice: 'StateChoice' from Kingston.<br/>
		/// </remarks>
		public union CooldownStartsOnUnion(StartCondition, StateChoice);

		/// <summary>
		/// The type of BTCooldownNode.CoolDownTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBTBlackboardValueData: 'BTBlackboardValueData' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union CoolDownTimeUnion(IBTBlackboardValueData, float);

		/// <remarks>
		/// CooldownTime: 'BTBlackboardValueData' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData CooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownStartsOn: 'StartCondition' in FC25, FC26, Glacier, Madden25, Madden26, 'StateChoice' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2 in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		CooldownStartsOnUnion CooldownStartsOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReturnChildStatus: 'Boolean' in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool ReturnChildStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolDownTime: 'BTBlackboardValueData' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { ValueData: { Vec3Value: { X: 0.0, Y: 0.0, Z: 0.0 }, Variable: { VariableTypeInfo: { TypeInfo: null, Asset: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, blackboardIndex: 0, VariableNameHash: 0, VariableIndex: 0 }, DataValue: null, DataType: { TypeInfo: null, Asset: null }, EnumName: null, VariableType: 0, IntValue: 0, EnumValue: 0, FloatValue: 0.0, BoolValue: false, isBound: false } } in Glacier, 1.0 in Kingston.<br/>
		/// </remarks>
		CoolDownTimeUnion CoolDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
