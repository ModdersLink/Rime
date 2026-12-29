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
	/// PrototypePhysicsBodyComponent, declared in Kingston, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Talladega.<br/>
	/// </remarks>
	public interface IPrototypePhysicsBodyComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Mass: 'Float32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 1.0 in Kingston, Talladega.<br/>
		/// </remarks>
		float Mass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrincipalAxesOfInertia: 'Quat' in Kingston, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } in Kingston, { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Talladega.<br/>
		/// </remarks>
		IQuat PrincipalAxesOfInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnitMassInverseInertia: 'Vec3' in Kingston, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Kingston, { x: 1.0, y: 1.0, z: 1.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 UnitMassInverseInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterOfMassOffset: 'Vec3' in Kingston, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston, { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 CenterOfMassOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearDrag: 'Float32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 0.0 in Kingston, Talladega.<br/>
		/// </remarks>
		float LinearDrag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularDrag: 'Float32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 0.0 in Kingston, Talladega.<br/>
		/// </remarks>
		float AngularDrag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionType: 'RigidBodyMotionType' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 2 in Kingston, Talladega.<br/>
		/// </remarks>
		RigidBodyMotionType MotionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
