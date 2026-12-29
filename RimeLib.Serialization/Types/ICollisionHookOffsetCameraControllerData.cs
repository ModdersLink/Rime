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
	/// CollisionHookOffsetCameraControllerData, declared in PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ICollisionHookOffsetCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// BoneNameHash: 'UInt32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		uint BoneNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'DynamicCameraVec3' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// Default: { Value: { x: 0.0, y: 1.65, z: 0.0 }, Variable: null } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IDynamicCameraVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetIndex: 'CollisionHookTargetIndex' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		CollisionHookTargetIndex TargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
