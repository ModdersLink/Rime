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
	/// VehiclePidData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IVehiclePidData :
		IAsset
	{
		/// <remarks>
		/// BasicPidThrottle: 'BasicPidThrottleData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IBasicPidThrottleData? BasicPidThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptivePidSteering: 'AdaptivePidSteeringData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAdaptivePidSteeringData? AdaptivePidSteering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptivePidThrottle: 'AdaptivePidThrottleData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAdaptivePidThrottleData? AdaptivePidThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptiveGasBrake: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool AdaptiveGasBrake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
