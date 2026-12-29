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
	/// VehicleActorData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IVehicleActorData :
		INFSAIActorData
	{
		/// <remarks>
		/// Role: 'EActorRole' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 4 in NFS12.<br/>
		/// </remarks>
		EActorRole Role
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationMethod: 'ENavMethod' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 4 in NFS12.<br/>
		/// </remarks>
		ENavMethod NavigationMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationLaneFilter: 'NavLaneFilter' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { LaneDirection: 1, Road: false, Verge: false, Traffic: true, Parking: false, Barrier: false, Shoulder: false, Sidewalk: false, DriveThru: false, MedianFlat: false, MedianRaised: false, Curb: false } in NFS12.<br/>
		/// </remarks>
		INavLaneFilter NavigationLaneFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationProperties: 'NavProperties' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { NavigationAvoidRange: 30.0, OffTrailResetTime: 0.2, NavigationRange: 40.0, RacingLine: false, MultipleLane: false, Avoidance: true, Prediction: false, ObeyIntersection: false, TargetTrailCenter: false, MovementStuckReset: true, OffTrailReset: false, RacingCurvature: false, Cookies: true } in NFS12.<br/>
		/// </remarks>
		INavProperties NavigationProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseSkill: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1.0 in NFS12.<br/>
		/// </remarks>
		float BaseSkill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsProp: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool IsProp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
