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
	/// SpeedCameraEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface ISpeedCameraEntityData :
		IEntityData
	{
		/// <remarks>
		/// IsCollected: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool IsCollected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerHalfExtents: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IVec3 TriggerHalfExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerPosition: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform TriggerPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocatorPosition: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform LocatorPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
