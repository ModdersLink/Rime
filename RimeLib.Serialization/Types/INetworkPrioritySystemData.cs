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
	/// NetworkPrioritySystemData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface INetworkPrioritySystemData
	{
		/// <remarks>
		/// Euclidian: 'NetworkPrioritySystemSettingsEuclidian' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { ThreshholdsInMetersPerBucket: null } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		INetworkPrioritySystemSettingsEuclidian Euclidian
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalSettings: 'NetworkPrioritySystemSettingsGlobal' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { PropagationTickLimitsPerBucket: null } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		INetworkPrioritySystemSettingsGlobal GlobalSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cone: 'NetworkPrioritySystemSettingsCone' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { FarBehindCameraBucket: 5, MaxCameraFovDeg: 20.0, ForwardViewBucket: 2, NearbyRadius: 15.0, MinCameraFovDeg: 50.0, CameraFovBiasDeg: 10.0, PeripheralViewBucket: 4, NearbyRadiusBucket: 1 } in Dingo, { PeripheralViewBucket: 4, NearbyRadius: 15.0, ForwardViewBucket: 2, MaxCameraFovDeg: 20.0, CameraFovBiasDeg: 10.0, NearbyRadiusBucket: 1, MinCameraFovDeg: 50.0, FarBehindCameraBucket: 5 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		INetworkPrioritySystemSettingsCone Cone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
