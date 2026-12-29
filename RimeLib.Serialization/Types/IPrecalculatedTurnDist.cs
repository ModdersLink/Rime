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
	/// PrecalculatedTurnDist, declared in FC25, FC26, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IPrecalculatedTurnDist
	{
		/// <remarks>
		/// TableDef: 'PrecalculatedTableDefinition' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } } in FC25, FC26.<br/>
		/// </remarks>
		IPrecalculatedTableDefinition TableDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnSpeedDef: 'PrecalculatedMaxSpeedTableDefinition' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } } in FC25, FC26.<br/>
		/// </remarks>
		IPrecalculatedMaxSpeedTableDefinition TurnSpeedDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrasticTurnDef: 'PrecalculatedDrasticTableDefinition' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } } in FC25, FC26.<br/>
		/// </remarks>
		IPrecalculatedDrasticTableDefinition DrasticTurnDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAccelRangeExtrapolation: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableAccelRangeExtrapolation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPrecalculating: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsPrecalculating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeOfMaxTurnSpeed: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, 35144 in FC26.<br/>
		/// </remarks>
		int SizeOfMaxTurnSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeOfDrasticTurn: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int SizeOfDrasticTurn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrasticTurnInitiated: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool DrasticTurnInitiated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTurnDist: 'UInt8[]' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<byte> MinTurnDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTurnSpeed: 'UInt8[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<byte> MaxTurnSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrasticAngle: 'UInt8[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<byte> DrasticAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveAngleInc: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MoveAngleInc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedInc: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float SpeedInc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveAngleIncInv: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float MoveAngleIncInv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedIncInv: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float SpeedIncInv
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxMoveAngleIdx: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MaxMoveAngleIdx
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeedIdx: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MaxSpeedIdx
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumMoveAngles: 'Int32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int NumMoveAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSpeeds: 'Int32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int NumSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
