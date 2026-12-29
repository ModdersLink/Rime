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
	/// FilterPlayerParams, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFilterPlayerParams
	{
		/// <remarks>
		/// PlayerRanges: 'PlayerRangeParams' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { MaximumSideVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MinimumNumberVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MinimumSideVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MaximumNumberVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MaximumNumber: 100, MinimumSide: 0, MaximumSide: 0, MinimumNumber: -100 } in Madden25, Madden26.<br/>
		/// </remarks>
		IPlayerRangeParams PlayerRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignmentSide: 'BlackboardBlockingSide' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardBlockingSide AlignmentSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchupSide: 'BlackboardBlockingSide' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardBlockingSide MatchupSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeLineBlockers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeLineBlockers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyLeadBlockers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool OnlyLeadBlockers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeOnBallDefenders: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeOnBallDefenders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeLeadBlockers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ExcludeLeadBlockers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMatchupRange: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseMatchupRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeShellReceivers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeShellReceivers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeOutsideDefenders: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeOutsideDefenders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeShellDefenders: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeShellDefenders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeBackfieldBlockers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeBackfieldBlockers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeOtherReceivers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeOtherReceivers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeOffBallDefenders: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeOffBallDefenders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
