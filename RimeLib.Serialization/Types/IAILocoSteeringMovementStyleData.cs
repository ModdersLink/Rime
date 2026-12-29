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
	/// AILocoSteeringMovementStyleData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAILocoSteeringMovementStyleData :
		IDataContainer
	{
		/// <remarks>
		/// Params: 'AILocoSteeringParameterSet' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { FacingTravelDiffDegreesVsSpeedModifier: null, AngleVsCornerRadius: null, SlopeVsSpeedModifier: null, SpeedVsFaceAngleVelocity: null, SpeedVsDeceleration: null, GoalAlignmentAngleVsDuration: null, RadiusVsSpeedModifier: null, BlockedSpeedVsDeceleration: null, SpeedVsAcceleration: null, LinkDistanceTolerance: 0.8, EdgeAllowance: 0.25, FullStopAccel: 4.0, TopSpeed: 5.0, FullStopMinAngleForHazards: -1.0, Friction: 0.04, GoalOrientationTicks: 60.0, FullStopMinAngle: 90.0, EnableRoundedPathAtGoal: false } in Morrison.<br/>
		/// </remarks>
		IAILocoSteeringParameterSet Params
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementModes: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint MovementModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
