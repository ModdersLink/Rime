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
	/// NetworkPrioritySystemSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface INetworkPrioritySystemSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Settings: 'NetworkPrioritySystemData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Euclidian: { ThreshholdsInMetersPerBucket: null }, GlobalSettings: { PropagationTickLimitsPerBucket: null }, Cone: { FarBehindCameraBucket: 5, MaxCameraFovDeg: 20.0, ForwardViewBucket: 2, NearbyRadius: 15.0, MinCameraFovDeg: 50.0, CameraFovBiasDeg: 10.0, PeripheralViewBucket: 4, NearbyRadiusBucket: 1 } } in Dingo, { Euclidian: { ThreshholdsInMetersPerBucket: null }, GlobalSettings: { PropagationTickLimitsPerBucket: null }, Cone: { PeripheralViewBucket: 4, NearbyRadius: 15.0, ForwardViewBucket: 2, MaxCameraFovDeg: 20.0, CameraFovBiasDeg: 10.0, NearbyRadiusBucket: 1, MinCameraFovDeg: 50.0, FarBehindCameraBucket: 5 } } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		INetworkPrioritySystemData Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
