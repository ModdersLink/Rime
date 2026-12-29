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
	/// CarCurves, declared in Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ICarCurves
	{
		/// <remarks>
		/// SpeedCurves: 'LinearShape[]' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ILinearShape> SpeedCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocityVsSpeed: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve AngularVelocityVsSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoulderVelocityVsSpeedAtTurn: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve ShoulderVelocityVsSpeedAtTurn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoulderVelocityVsSpeedAtStraight: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve ShoulderVelocityVsSpeedAtStraight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelModifierVsAngularVelocity: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve AccelModifierVsAngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelModifierVsSpeedWhileTurning: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve AccelModifierVsSpeedWhileTurning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierVsAngularDeltaWhileUnbalance: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve ModifierVsAngularDeltaWhileUnbalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BalanceRecoveryVsTime: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve BalanceRecoveryVsTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocityVsSpeedWhileUnbalance: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve AngularVelocityVsSpeedWhileUnbalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoulderVelocityVsSpeedWhileUnbalance: 'LinearRunCurve' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Madden25, Madden26, none in Morrison.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26, { X: null, Y: null, NumPoints: 0 } in Morrison.<br/>
		/// </remarks>
		ILinearRunCurve ShoulderVelocityVsSpeedWhileUnbalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgilToTurnRateMod: 'LinearRunCurve' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26.<br/>
		/// </remarks>
		ILinearRunCurve AgilToTurnRateMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpScaleVsAgility: 'LinearRunCurve' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26.<br/>
		/// </remarks>
		ILinearRunCurve WarpScaleVsAgility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeedVsTurnAmount: 'LinearRunCurve' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { X_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, X_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X000: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Y_X001: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, NumPoints: 0, Enabled: false } in Madden25, Madden26.<br/>
		/// </remarks>
		ILinearRunCurve MaxSpeedVsTurnAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcTurnDist: 'PrecalculatedTurnDist' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// Default: { MoveAngleInc: 0.0, SpeedInc: 0.0, MoveAngleIncInv: 0.0, SpeedIncInv: 0.0, MaxMoveAngleIdx: 0.0, MaxSpeedIdx: 0.0, MaxSpeed: 0.0, NumMoveAngles: 0, NumSpeeds: 0, MinTurnDist: null } in Madden25, Madden26, { MoveAngleInc: 0.0, SpeedInc: 0.0, MaxMoveAngleIdx: 0.0, MaxSpeedIdx: 0.0, MaxSpeed: 0.0, NumMoveAngles: 0, NumSpeeds: 0, MinTurnDist: null } in Morrison.<br/>
		/// </remarks>
		IPrecalculatedTurnDist PrecalcTurnDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularVelForShoulderCurves: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float MaxAngularVelForShoulderCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EllipticalModelTurnRateMod: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float EllipticalModelTurnRateMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePercentageCurve: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UsePercentageCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBalance: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool UseBalance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAngularVelocity: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1000.0 in Morrison.<br/>
		/// </remarks>
		float TargetAngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunCurveName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string RunCurveName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerateCarCurvesParams: 'UInt8[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<byte> GenerateCarCurvesParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LenGenerateCarCurvesParams: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int LenGenerateCarCurvesParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
