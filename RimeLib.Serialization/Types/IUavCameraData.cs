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
	/// UavCameraData, declared in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IUavCameraData :
		ITargetCameraData
	{
		/// <remarks>
		/// ViewDistance: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ViewDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDistanceCurve: 'CameraSineCurveData[]' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ICameraSineCurveData> ViewDistanceCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngle: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 15.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ViewAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngleCurve: 'CameraSineCurveData[]' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ICameraSineCurveData> ViewAngleCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSpeed: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 3.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float RotationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSpeedCurve: 'CameraSineCurveData[]' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ICameraSineCurveData> RotationSpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomFov: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 6.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ZoomFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomDelay: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 3.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ZoomDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomTransitionTime: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ZoomTransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fov: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 18.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Fov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusPoint: 'UavCameraPointData' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MinTime: 0.0, MaxTime: 0.0, Speed: 0.0, AccelerationTime: 0.0 } in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IUavCameraPointData FocusPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterPoint: 'UavCameraPointData' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MinTime: 0.0, MaxTime: 0.0, Speed: 0.0, AccelerationTime: 0.0 } in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IUavCameraPointData CenterPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpWeightDistance: 'Float32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10.0 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float UpWeightDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
