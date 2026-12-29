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
	/// WriteCollisionHookFromInputCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IWriteCollisionHookFromInputCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// InputVec3: 'DynamicCameraVec3' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: null } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraVec3 InputVec3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetIndex: 'CollisionHookTargetIndex' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		CollisionHookTargetIndex TargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
