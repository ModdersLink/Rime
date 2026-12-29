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
	/// AnselSettings, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IAnselSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ConfigTranslationalSpeedInWorldUnitsPerSecond: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 3.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ConfigTranslationalSpeedInWorldUnitsPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigRight: 'Vec3' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus, { X: 1.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 ConfigRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigUp: 'Vec3' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 1.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 ConfigUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigForward: 'Vec3' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: -1.0 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 0.0, Z: -1.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 ConfigForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraOffsetFPS: 'Vec3' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.25, z: -1.6 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 0.25, Z: -1.6 } in Kingston.<br/>
		/// </remarks>
		IVec3 CameraOffsetFPS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigRotationalSpeedInDegreesPerSecond: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 45.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ConfigRotationalSpeedInDegreesPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigMetersInWorldUnit: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ConfigMetersInWorldUnit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigCaptureLatency: 'UInt32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Kingston, Walrus, 1 in Incom.<br/>
		/// </remarks>
		uint ConfigCaptureLatency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigCaptureSettleLatency: 'UInt32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		uint ConfigCaptureSettleLatency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigTitleNameUtf8: 'CString' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		string ConfigTitleNameUtf8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SessionConfigMaximumFovInDegrees: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 140.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float SessionConfigMaximumFovInDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRadius: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Kingston, Walrus, 1.0 in Incom.<br/>
		/// </remarks>
		float CameraRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraMaxWanderDistance: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 30.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CameraMaxWanderDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraPriority: 'Int32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 2147483647 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		int CameraPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Kingston, true in Walrus.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
