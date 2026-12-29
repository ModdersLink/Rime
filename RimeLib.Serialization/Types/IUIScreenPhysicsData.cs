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
	/// UIScreenPhysicsData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIScreenPhysicsData :
		IEntityData
	{
		/// <remarks>
		/// CameraShakeScalar: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: -1.0, y: 1.0, z: 1.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 CameraShakeScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAccelerationScalar: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: -1.0, y: 1.0, z: 1.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 PlayerAccelerationScalar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
