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
	/// RunCurveWrapperAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IRunCurveWrapperAsset :
		IAntAsset
	{
		/// <remarks>
		/// RunCurveAsset: 'RunCurveAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IRunCurveAsset? RunCurveAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalculatedTurnDistTable: 'PrecalculatedTurnDist' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { TableDef: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } }, TurnSpeedDef: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } }, DrasticTurnDef: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } }, EnableAccelRangeExtrapolation: false, IsPrecalculating: false, SizeOfMaxTurnSpeed: 0, SizeOfDrasticTurn: 0, DrasticTurnInitiated: false, MinTurnDist: null, MaxTurnSpeed: null, DrasticAngle: null } in FC25.<br/>
		/// </remarks>
		IPrecalculatedTurnDist PrecalculatedTurnDistTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalculatedTurnPathTable: 'PrecalculatedTurnPath' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { TableDef: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } }, EnableAccelRangeExtrapolation: false, IsPrecalculating: false, SizeOfEndStateArray: 0, EndStates: null } in FC25.<br/>
		/// </remarks>
		IPrecalculatedTurnPath PrecalculatedTurnPathTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalculatedReachRangeTable: 'PrecalculatedReachRange' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { TableDef: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null }, TimeFloors: null }, EnableAccelRangeExtrapolation: false, IsPrecalculating: false, SizeOfReachCircleArray: 0, ReachCircles: null } in FC25.<br/>
		/// </remarks>
		IPrecalculatedReachRange PrecalculatedReachRangeTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnPathModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnPathModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnPathDrasticModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnPathDrasticModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachRangeModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? ReachRangeModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnDistModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnDistModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnAngleModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnAngleModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnSpeedModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnSpeedModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnDistDrasticModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnDistDrasticModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnAngleDrasticModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnAngleDrasticModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnSpeedDrasticModelTable: 'CompiledModelTableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICompiledModelTableAsset? TurnSpeedDrasticModelTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunCurveDNNHash: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		uint RunCurveDNNHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DNN_Enable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool DNN_Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
