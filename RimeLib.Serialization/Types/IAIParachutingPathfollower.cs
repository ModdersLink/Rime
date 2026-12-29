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
	/// AIParachutingPathfollower, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAIParachutingPathfollower :
		IAIPathfollower
	{
		/// <remarks>
		/// MoveSpeeds: 'MoveSpeedMultipliers' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { InvestigateSlowWalkMoveSpeedMultiplier: 0.25, InvestigateRunMoveSpeedMultiplier: 1.0, RunMoveSpeedMultiplier: 1.0, WalkMoveSpeedMultiplier: 0.45, InvestigateWalkMoveSpeedMultiplier: 0.45, PatrolMoveSpeedMultiplier: 0.45 } in Glacier.<br/>
		/// </remarks>
		new IMoveSpeedMultipliers MoveSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float YawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAimingStartThreshold: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 10.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AllowAimingStartThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float PitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDistance: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 10.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float LookAheadDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAimingEndThreshold: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 20.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AllowAimingEndThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteerAheadDistance: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SteerAheadDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookDown: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool LookDown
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
		/// StrafeController: 'PIDData' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Q: 2.0, MaxITerm: 1.0, MaxPTerm: 1.0, ErrorSumDecay: 0.05, D: 0.0, P: 0.4, MaxErrorSum: 10.0, MaxError: 1.0, MaxOutput: 1.0, I: 0.0, MaxQTerm: 1.0, MaxDTerm: 1.0 } in Kingston.<br/>
		/// </remarks>
		IPIDData StrafeController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxStrafeSpeed: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 3.0 in Kingston.<br/>
		/// </remarks>
		float MaxStrafeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxForwardSpeed: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 18.0 in Kingston.<br/>
		/// </remarks>
		float MaxForwardSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldHandlesWhileSteering: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool HoldHandlesWhileSteering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
