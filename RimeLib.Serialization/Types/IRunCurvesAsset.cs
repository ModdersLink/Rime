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
	/// RunCurvesAsset, declared in Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRunCurvesAsset :
		IBaseRunCurveAsset,
		IAntAsset
	{
		/// <remarks>
		/// RunCurves: 'AntAsset[]' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IAntAsset?> RunCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Curve: 'LinearRunCurve[]' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ILinearRunCurve> Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shapes: 'LinearShape[]' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<ILinearShape> Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcTurnDist: 'PrecalculatedTurnDist' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// Default: { MoveAngleInc: 0.0, SpeedInc: 0.0, MoveAngleIncInv: 0.0, SpeedIncInv: 0.0, MaxMoveAngleIdx: 0.0, MaxSpeedIdx: 0.0, MaxSpeed: 0.0, NumMoveAngles: 0, NumSpeeds: 0, MinTurnDist: null } in Madden25, { MoveAngleInc: 0.0, SpeedInc: 0.0, MaxMoveAngleIdx: 0.0, MaxSpeedIdx: 0.0, MaxSpeed: 0.0, NumMoveAngles: 0, NumSpeeds: 0, MinTurnDist: null } in Morrison.<br/>
		/// </remarks>
		IPrecalculatedTurnDist PrecalcTurnDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPrecalcSpeed: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.5 in Madden25.<br/>
		/// </remarks>
		float MaxPrecalcSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPrecalcAccelAttr: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.25 in Madden25.<br/>
		/// </remarks>
		float MinPrecalcAccelAttr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrictionModelTurnRateModifier: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25.<br/>
		/// </remarks>
		float FrictionModelTurnRateModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularVelForShoulderCurves: 'Float32' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden25, Morrison.<br/>
		/// </remarks>
		float MaxAngularVelForShoulderCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCruiseSpeed: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25.<br/>
		/// </remarks>
		float MaxCruiseSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultLowUrgency: 'Boolean' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Morrison.<br/>
		/// </remarks>
		bool UseDefaultLowUrgency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUrgencyBucketCurves: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool UseUrgencyBucketCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumMoveAngles: 'UInt8' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 11 in Madden25, Morrison.<br/>
		/// </remarks>
		byte PrecalcNumMoveAngles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumSpeeds: 'UInt8' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: 11 in Madden25, 21 in Morrison.<br/>
		/// </remarks>
		byte PrecalcNumSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumAttrs: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 5 in Madden25.<br/>
		/// </remarks>
		byte PrecalcNumAttrs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumSmoothness: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2 in Madden25.<br/>
		/// </remarks>
		byte PrecalcNumSmoothness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumDistanceSteps: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 42 in Madden25.<br/>
		/// </remarks>
		byte PrecalcNumDistanceSteps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumReachRangeSpeeds: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 11 in Madden25.<br/>
		/// </remarks>
		byte PrecalcNumReachRangeSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecalcNumReachRangeTimes: 'UInt8' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 8 in Madden25.<br/>
		/// </remarks>
		byte PrecalcNumReachRangeTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuildTurnPathTables: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool BuildTurnPathTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuildReachRangeTables: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool BuildReachRangeTables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
