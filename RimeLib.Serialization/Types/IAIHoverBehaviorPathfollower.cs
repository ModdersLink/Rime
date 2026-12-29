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
	/// AIHoverBehaviorPathfollower, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IAIHoverBehaviorPathfollower :
		IAIPathfollower
	{
		/// <remarks>
		/// ManeuverBehaviors: 'AISteeringBehaviorData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> ManeuverBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleBehaviors: 'AISteeringBehaviorData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> IdleBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlyingBehaviors: 'AISteeringBehaviorData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> FlyingBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingBehaviors: 'AISteeringBehaviorData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> LandingBehaviors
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
		/// PassiveTargetTime: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 5.0 in Kingston.<br/>
		/// </remarks>
		float PassiveTargetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightCheckLookAheadMin: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 50.0 in Kingston.<br/>
		/// </remarks>
		float HeightCheckLookAheadMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringLookAheadMin: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 25.0 in Kingston.<br/>
		/// </remarks>
		float SteeringLookAheadMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimToTarget: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool AimToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
