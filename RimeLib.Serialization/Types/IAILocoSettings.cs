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
	/// AILocoSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAILocoSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// EarlyNavLinkTriggerDistanceProvider: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? EarlyNavLinkTriggerDistanceProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateOnSpotSettings: 'AILocoRotateOnSpotSettings' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAILocoRotateOnSpotSettings? RotateOnSpotSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DbgMovementModeStrings: 'CString[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<string> DbgMovementModeStrings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringSettings: 'AILocoSteeringSettingsData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAILocoSteeringSettingsData? SteeringSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceSettings: 'AILocoAvoidanceSettings' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { TimeToConsider: 1.4, AvoidanceGroupsToAvoid: 4294967295, IdealFollowDistance: 2.0, AvoidanceGroup: 1, MinRelativeFollowSpeed: 0.66, ObstacleRadius: 0.4, AvoidanceGroupsToFollow: 0, DistanceToStopForBlockage: 0.0, AvoidanceGroupsThatBlock: 4294967295, AllowMovingAvoidsOnLeft: true, AllowMovingAvoidsOnRight: true } in Morrison.<br/>
		/// </remarks>
		IAILocoAvoidanceSettings AvoidanceSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepulsorSettings: 'AILocoRepulsorSettings' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Categories: 1, ExclusionCategories: 0, MovementCapsuleTimeAhead: 0.5, ExtraRepulsionDistance: 0.1, RepulsorHeight: 0.0, RepulsionRadius: -0.1, RepulsorWeight: 100.0, IsRepulsionRadiusRelative: true, RepulsionEnabled: true } in Morrison.<br/>
		/// </remarks>
		IAILocoRepulsorSettings RepulsorSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavLinkEarlyTriggerFacingToleranceDegrees: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 30.0 in Morrison.<br/>
		/// </remarks>
		float NavLinkEarlyTriggerFacingToleranceDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothStopDelay: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float SmoothStopDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothStopMinSpeedToTrigger: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.25 in Morrison.<br/>
		/// </remarks>
		float SmoothStopMinSpeedToTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothStopDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float SmoothStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedInSinglePlayerMode: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AllowedInSinglePlayerMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowStrafing: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool AllowStrafing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
