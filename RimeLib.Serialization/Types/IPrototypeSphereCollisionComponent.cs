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
	/// PrototypeSphereCollisionComponent, declared in Kingston, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Talladega.<br/>
	/// </remarks>
	public interface IPrototypeSphereCollisionComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Material: 'MaterialDecl' in Kingston, Talladega.<br/>
		/// Flags: Blittable in Kingston, Talladega.<br/>
		/// Default: { Packed: 0 } in Kingston, Talladega.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapePreset: 'PhysicsShapePreset' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: -1460284220 in Kingston, Talladega.<br/>
		/// </remarks>
		PhysicsShapePreset ShapePreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 1.0 in Kingston, Talladega.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'Vec3' in Kingston, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston, { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
