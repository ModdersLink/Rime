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
	/// CheckInitTechniqueNodeData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICheckInitTechniqueNodeData :
		IFootballTaskNodeData
	{
		/// <remarks>
		/// CoverageState: 'BlackboardManCoverageStateId' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		BlackboardManCoverageStateId CoverageState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitTechnique: 'BlackboardManCoverageTechniqueId' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		BlackboardManCoverageTechniqueId InitTechnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Receiver: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25.<br/>
		/// </remarks>
		IBTBlackboardValueData Receiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldUseInitialTechnique: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25.<br/>
		/// </remarks>
		IBTBlackboardValueData ShouldUseInitialTechnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Technique: 'BTBlackboardValueData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData Technique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
