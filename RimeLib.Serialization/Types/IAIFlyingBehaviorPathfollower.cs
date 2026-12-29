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
	/// AIFlyingBehaviorPathfollower, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAIFlyingBehaviorPathfollower :
		IAIPathfollower
	{
		/// <remarks>
		/// SteeringLookAheadMin: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 25.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SteeringLookAheadMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxMoveSpeed: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float MaxMoveSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData RollController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData YawController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData PitchController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData ThrottleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YOffset2: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 300.0 in Kingston.<br/>
		/// </remarks>
		float YOffset2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dist2: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 250.0 in Kingston.<br/>
		/// </remarks>
		float Dist2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumPitchVelocity: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float MaximumPitchVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YOffset1: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 100.0 in Kingston.<br/>
		/// </remarks>
		float YOffset1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYawAngleDiff: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float MaxYawAngleDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumYawVelocity: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 10.0 in Kingston.<br/>
		/// </remarks>
		float MaximumYawVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dist1: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 150.0 in Kingston.<br/>
		/// </remarks>
		float Dist1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitchAngleDiff: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float MaxPitchAngleDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRollAngle: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 60.0 in Kingston.<br/>
		/// </remarks>
		float MaxRollAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YOffset0: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float YOffset0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Dist0: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 50.0 in Kingston.<br/>
		/// </remarks>
		float Dist0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAngleDiffForMaxRollAngle: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 30.0 in Kingston.<br/>
		/// </remarks>
		float YawAngleDiffForMaxRollAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 75.0 in Kingston.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquaredRollAngleCurve: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool SquaredRollAngleCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x66dd2e26: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool _field_0x66dd2e26
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLevelOutRoll: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool AutoLevelOutRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
