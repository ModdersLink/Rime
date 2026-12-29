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
	/// CinebotCameraComponentProxyData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// Default of ProxyData.SourceType: "RaceCommon.CinebotCameraComponentData" in Genesis, Jupiter, "RaceShared.CinebotCameraComponentData" in Roboto.<br/>
	/// </remarks>
	public interface ICinebotCameraComponentProxyData :
		IComponentProxyData
	{
		/// <remarks>
		/// OverrideParametersFarTest: 'ExternalDrivingParametersContainer' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IExternalDrivingParametersContainer? OverrideParametersFarTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactDirectionAndMagnitude: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 ImpactDirectionAndMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideParametersNearTest: 'ExternalDrivingParametersContainer' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IExternalDrivingParametersContainer? OverrideParametersNearTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
