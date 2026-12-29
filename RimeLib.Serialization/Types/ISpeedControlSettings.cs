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
	/// SpeedControlSettings, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ISpeedControlSettings :
		IDataContainer
	{
		/// <remarks>
		/// MoveSpeed: 'MoveSpeed' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1 in Casablanca.<br/>
		/// </remarks>
		MoveSpeed MoveSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToDestination: 'SpeedControlDistanceRange' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { EvaluationMode: 1, DistanceToDestinationBegin: 0.0, DistanceToDestinationStop: 0.0, Enabled: true, RequireActivePath: false, RequireLineOfSightToTarget: false, RequireNoLineOfSightToTarget: false } in Casablanca.<br/>
		/// </remarks>
		ISpeedControlDistanceRange DistanceToDestination
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToTarget: 'SpeedControlTargetRange' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { DistanceToTargetBegin: -1.0, DistanceToTargetStopLower: 0.0, DistanceToTargetStopUpper: 0.0, PathAngleToTargetMin: 0.0, PathAngleToTargetMax: 180.0, Enabled: true, RequireLineOfSightToTarget: false, RequireNoLineOfSightToTarget: false } in Casablanca.<br/>
		/// </remarks>
		ISpeedControlTargetRange DistanceToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cover: 'SpeedControlCoverFilter' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Enabled: false, OpenCovers: true, ProtectiveCovers: true } in Casablanca.<br/>
		/// </remarks>
		ISpeedControlCoverFilter Cover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPhysicsDrivenLoco: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool IsPhysicsDrivenLoco
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
