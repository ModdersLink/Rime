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
	/// JumpEntityData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IJumpEntityData :
		IEntityData
	{
		/// <remarks>
		/// MinJumpDistance: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float MinJumpDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerHalfExtents: 'Vec3' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IVec3 TriggerHalfExtents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerPosition: 'LinearTransform' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter.<br/>
		/// </remarks>
		ILinearTransform TriggerPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCollected: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: false in Genesis, Jupiter.<br/>
		/// </remarks>
		bool IsCollected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
