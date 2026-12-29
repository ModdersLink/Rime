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
	/// TargetLockBoomArmCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITargetLockBoomArmCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// BoomOffset: 'DynamicCameraVec3' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: null } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraVec3 BoomOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedYawDamping: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: -1.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat LockedYawDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSmoothingStiffness: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 0.1 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat TargetSmoothingStiffness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockedYawSpeedLimit: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: -1.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat LockedYawSpeedLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoomLengthMultiplier: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat BoomLengthMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputComponent: 'TwoDimensionalInputCameraControllerData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITwoDimensionalInputCameraControllerData? InputComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DampingComponent: 'BoomArmCameraControllerDampingComponentData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoomArmCameraControllerDampingComponentData? DampingComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawPitchAngularity: 'CameraVariableAngularity' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		CameraVariableAngularity YawPitchAngularity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockedDegreesOfFreedom: 'BoomArmDegreesOfFreedom' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2 in Morrison.<br/>
		/// </remarks>
		BoomArmDegreesOfFreedom UnlockedDegreesOfFreedom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InheritLocalUpAxis: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool InheritLocalUpAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
