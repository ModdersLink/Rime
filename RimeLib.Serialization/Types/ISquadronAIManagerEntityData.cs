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
	/// SquadronAIManagerEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISquadronAIManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// SpatialLimits: 'SquadronAISpatialLimits' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Walrus.<br/>
		/// Default: { MaxHeight: 8192.0, MinHeight: 0.0, UseHeightLimits: false } in Walrus.<br/>
		/// </remarks>
		ISquadronAISpatialLimits SpatialLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLocomotionSettings: 'SquadronAIDrivenLocomotionSettings' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISquadronAIDrivenLocomotionSettings? DefaultLocomotionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionAvoidanceSettings: 'SquadronAICollisionAvoidanceManagerSettings' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISquadronAICollisionAvoidanceManagerSettings? CollisionAvoidanceSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAimingAbilitySettings: 'AimingAbilityData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IAimingAbilityData? DefaultAimingAbilitySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightOverride: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 8192.0 in Walrus.<br/>
		/// </remarks>
		float MaxHeightOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHeightOverride: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float MinHeightOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionAvoidanceAdjustmentLerpMaxAge: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 8 in Walrus.<br/>
		/// </remarks>
		int CollisionAvoidanceAdjustmentLerpMaxAge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSquadronTargetingUpdatesPerFrame: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1 in Walrus.<br/>
		/// </remarks>
		int NumSquadronTargetingUpdatesPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumberOfRaycastUpdatesPerFrame: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 20 in Walrus.<br/>
		/// </remarks>
		uint MaxNumberOfRaycastUpdatesPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumberOfSphereTestUpdatesPerFrame: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 8 in Walrus.<br/>
		/// </remarks>
		uint MaxNumberOfSphereTestUpdatesPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRecoveryTravelDistance: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.5 in Walrus.<br/>
		/// </remarks>
		float MinRecoveryTravelDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRecoveryThrottle: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.1 in Walrus.<br/>
		/// </remarks>
		float MinRecoveryThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseHeightLimitsOverride: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool UseHeightLimitsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartActive: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool StartActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
