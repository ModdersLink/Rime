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
	/// NumberPlayersParams, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface INumberPlayersParams
	{
		/// <remarks>
		/// NumberingFilters: 'FilterPlayerParams' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { PlayerRanges: { MaximumSideVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MinimumNumberVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MinimumSideVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MaximumNumberVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MaximumNumber: 100, MinimumSide: 0, MaximumSide: 0, MinimumNumber: -100 }, AlignmentSide: 0, MatchupSide: 0, IncludeLineBlockers: false, OnlyLeadBlockers: false, IncludeOnBallDefenders: false, ExcludeLeadBlockers: false, UseMatchupRange: false, IncludeShellReceivers: false, IncludeOutsideDefenders: false, IncludeShellDefenders: false, IncludeBackfieldBlockers: false, IncludeOtherReceivers: false, IncludeOffBallDefenders: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IFilterPlayerParams NumberingFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockerFilters: 'FilterPlayerParams' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { PlayerRanges: { MaximumSideVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MinimumNumberVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MinimumSideVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MaximumNumberVar: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } }, MaximumNumber: 100, MinimumSide: 0, MaximumSide: 0, MinimumNumber: -100 }, AlignmentSide: 0, MatchupSide: 0, IncludeLineBlockers: false, OnlyLeadBlockers: false, IncludeOnBallDefenders: false, ExcludeLeadBlockers: false, UseMatchupRange: false, IncludeShellReceivers: false, IncludeOutsideDefenders: false, IncludeShellDefenders: false, IncludeBackfieldBlockers: false, IncludeOtherReceivers: false, IncludeOffBallDefenders: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IFilterPlayerParams BlockerFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BacksideStopAtNumber: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData BacksideStopAtNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaysideStopAtNumber: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData PlaysideStopAtNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopAtNumber: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData StopAtNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIndex: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData PlayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartingNumber: 'BTBlackboardValueData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { ValueData: { Vec3Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: { VariableTypeInfo: { Asset: null, TypeInfo: null }, BlackboardInstanceGuid: "00000000-0000-0000-0000-000000000000", VariableType: 0, VariableIndex: 0, VariableNameHash: 0, BlackboardIndex: 0 }, DataValue: null, DataType: { Asset: null, TypeInfo: null }, EnumName: null, IntValue: 0, FloatValue: 0.0, VariableType: 0, EnumValue: 0, isBound: false, BoolValue: false } } in Madden25, Madden26.<br/>
		/// </remarks>
		IBTBlackboardValueData StartingNumber
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideToSetNumberedPlayersTo: 'BlackboardBlockingSide' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardBlockingSide SideToSetNumberedPlayersTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BacksideStopAtNumberInt: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		int BacksideStopAtNumberInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxOffBallPlayersNumbered: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 100 in Madden25, Madden26.<br/>
		/// </remarks>
		int MaxOffBallPlayersNumbered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberingMethod: 'BlackboardNumberMethod' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardNumberMethod NumberingMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartAtNumberInt: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int StartAtNumberInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopAtNumberInt: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		int StopAtNumberInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortedMethod: 'BlackboardBlockingSortMethods' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardBlockingSortMethods SortedMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterSide: 'BlackboardBlockingSide' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden25, Madden26.<br/>
		/// </remarks>
		BlackboardBlockingSide CenterSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaysideStopAtNumberInt: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		int PlaysideStopAtNumberInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeAlreadyNumberedPlayers: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IncludeAlreadyNumberedPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopNumberingAtBlockerCount: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool StopNumberingAtBlockerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
