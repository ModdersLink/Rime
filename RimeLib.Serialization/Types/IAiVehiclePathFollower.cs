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
	/// AiVehiclePathFollower, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAiVehiclePathFollower :
		IAIPathfollower
	{
		/// <remarks>
		/// SteeringBehaviorSettings: 'SteeringBehaviorsSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SteeringBehaviors: null, Directions: null, MaxAngleToForward: 180.0, DirectionCount: 12, SpeedImpact: 0.5, _field_0xe48a0fb6: 0.0, NewFactor: 0.0, OldFactor: 0.5, SteeringLookAheadMin: 0.5, LeftBias: 85, _field_0x00dc2d3a: false, StraightBias: 100, _field_0x924d9a15: true, _field_0xc3c463d5: false, RightBias: 95 } in Glacier.<br/>
		/// </remarks>
		ISteeringBehaviorsSettings SteeringBehaviorSettings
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
		/// OldFactor: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float OldFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngleToForward: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 180.0 in Glacier.<br/>
		/// </remarks>
		float MaxAngleToForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionCount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 12 in Glacier.<br/>
		/// </remarks>
		int DirectionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftBias: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 85 in Glacier.<br/>
		/// </remarks>
		byte LeftBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StraightBias: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100 in Glacier.<br/>
		/// </remarks>
		byte StraightBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightBias: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 95 in Glacier.<br/>
		/// </remarks>
		byte RightBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
