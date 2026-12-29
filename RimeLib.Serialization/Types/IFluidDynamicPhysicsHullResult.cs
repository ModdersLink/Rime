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
	/// FluidDynamicPhysicsHullResult, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25.<br/>
	/// </remarks>
	public interface IFluidDynamicPhysicsHullResult
	{
		/// <remarks>
		/// WorldTransform: 'LinearTransform' in Madden25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Madden25.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Vec3' in Madden25.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Madden25.<br/>
		/// </remarks>
		IVec3 Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Planes: 'Vec4[]' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// </remarks>
		IList<IVec4> Planes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullRadiusSqrd: 'Float32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float CullRadiusSqrd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0.0 in Madden25.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
