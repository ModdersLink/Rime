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
	/// CollisionAvoidanceCameraControllerData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ICollisionAvoidanceCameraControllerData :
		ICollisionCameraControllerData
	{
		/// <remarks>
		/// IgnoreThreshold: 'DynamicCameraFloat' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Variable: null, Value: -1.0 } in Excalibur.<br/>
		/// </remarks>
		IDynamicCameraFloat IgnoreThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearPlaneCollisionScalar: 'DynamicCameraFloat' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Variable: null, Value: 0.5 } in Excalibur.<br/>
		/// </remarks>
		IDynamicCameraFloat NearPlaneCollisionScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedCollisionRadius: 'DynamicCameraFloat' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Variable: null, Value: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IDynamicCameraFloat FixedCollisionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllablePropertyName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "Controllable" in Excalibur.<br/>
		/// </remarks>
		string ControllablePropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceTarget: 'CameraVec3Asset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ICameraVec3Asset? AvoidanceTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionRadiusMethod: 'CollisionRadiusMethod' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1 in Excalibur.<br/>
		/// </remarks>
		CollisionRadiusMethod CollisionRadiusMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreAllControllables: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IgnoreAllControllables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
