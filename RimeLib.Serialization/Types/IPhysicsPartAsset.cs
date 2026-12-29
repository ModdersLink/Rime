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
	/// PhysicsPartAsset, declared in FC25, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsPartAsset :
		IAntAsset
	{
		/// <remarks>
		/// UnitMassInertia: 'Vec3' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 UnitMassInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InverseBodyLTM: 'LinearTransform' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		ILinearTransform InverseBodyLTM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeProperty: 'VolumeProperty' in FC25, Madden25, Morrison.<br/>
		/// Flags: none in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IVolumeProperty? VolumeProperty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mass: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float Mass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Density: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 1.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float Density
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyState: 'BodyState_t' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		BodyState_t BodyState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLinearVelocity: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 100000.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxLinearVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularVelocity: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 100.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxAngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearDragRate: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.4 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float LinearDragRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularDragRate: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.4 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float AngularDragRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Restitution: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.5 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float Restitution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticFriction: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.6 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float StaticFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicFriction: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.3 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float DynamicFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
