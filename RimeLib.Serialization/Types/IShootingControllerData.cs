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
	/// ShootingControllerData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IShootingControllerData :
		ICinebotControllerData
	{
		/// <remarks>
		/// Pivot: 'ShootingControllerPivotData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Height: 2.0, Radius: { Minimum: 0.01, Maximum: 1.0, SoftZone: 1.0, HardZone: 0.0, PushSpring: 30.0, PushDamper: 1.0, PushTimer: 1.0, ReturnSpring: 30.0, ReturnDamper: 1.0, ReturnTimer: 1.0 }, Right: true } in NFS12.<br/>
		/// </remarks>
		IShootingControllerPivotData Pivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Arm: 'CinebotSprungArmData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Minimum: 0.01, Maximum: 1.0, SoftZone: 1.0, HardZone: 0.0, PushSpring: 30.0, PushDamper: 1.0, PushTimer: 1.0, ReturnSpring: 30.0, ReturnDamper: 1.0, ReturnTimer: 1.0 } in NFS12.<br/>
		/// </remarks>
		ICinebotSprungArmData Arm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'ShootingControllerInputData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ArmPitchControl: 5, PivotYawControl: 4, ZoomControl: 128, MaxPitch: 89.0, InputPolynomial: null, MinPitch: -89.0, UsePitchAcceleration: true, UseYawAcceleration: true } in NFS12.<br/>
		/// </remarks>
		IShootingControllerInputData Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomToTarget: 'ZoomToTargetData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MaxRange: 250.0, BiasAutoTarget: 0.5, LevelCeiling: 90.0, AngleLimit: 15.0, DistanceBias: 0.0, MinRange: 0.0, TargetBone: "Head", LevelHorizon: -90.0, DefaultAutoTarget: true, LevelOnMiss: true, Enabled: true } in NFS12.<br/>
		/// </remarks>
		IZoomToTargetData ZoomToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StickyAim: 'StickyAimData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { OwnSpeedInfluence: 0.5, MaxRange: 250.0, TargetSpeedInfluence: 0.5, UserInputMultiplier: 0.7, StartInputThreshold: 0.1, YawEffect: 1.0, PitchEffect: 1.0, Enabled: true } in NFS12.<br/>
		/// </remarks>
		IStickyAimData StickyAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevels: 'ShootingZoomLevelData[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IShootingZoomLevelData> ZoomLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetLock: 'TargetLockData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MaxDistance: 200.0, MinDistance: 1.0, Enabled: false } in NFS12.<br/>
		/// </remarks>
		ITargetLockData TargetLock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
