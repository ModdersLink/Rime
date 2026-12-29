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
	/// AIHelicopterPathfollower, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// Default of AiVehiclePathFollower.SteeringBehaviorSettings: { SteeringBehaviors: null, Directions: null, MaxAngleToForward: 180.0, DirectionCount: 12, SpeedImpact: 0.5, _field_0xe48a0fb6: 0.0, NewFactor: 0.0, OldFactor: 0.5, SteeringLookAheadMin: 25.0, LeftBias: 85, _field_0x00dc2d3a: false, StraightBias: 100, _field_0x924d9a15: true, _field_0xc3c463d5: false, RightBias: 95 } in Glacier.<br/>
	/// </remarks>
	public interface IAIHelicopterPathfollower :
		IAiVehiclePathFollower
	{
		/// <remarks>
		/// FlyingBehaviors: 'AISteeringBehaviorData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> FlyingBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingBehaviors: 'AISteeringBehaviorData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAISteeringBehaviorData?> LandingBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringLookAheadMin: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 25.0 in Glacier.<br/>
		/// </remarks>
		float SteeringLookAheadMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightCheckLookAheadMin: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 50.0 in Glacier.<br/>
		/// </remarks>
		float HeightCheckLookAheadMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
