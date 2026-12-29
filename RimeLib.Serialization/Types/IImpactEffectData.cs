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
	/// ImpactEffectData, declared in Casablanca, Glacier, Kingston, Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Casablanca, Glacier, Kingston, ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IImpactEffectData
	{
		/// <remarks>
		/// ImpactRay: 'Vec3' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: -0.25, z: 0.0 } in Casablanca, { X: 0.0, Y: -0.25, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 ImpactRay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in Casablanca, Glacier, Kingston, Pamplona.<br/>
		/// Flags: Blittable in Casablanca, Glacier, Kingston, Pamplona.<br/>
		/// Default: { Packed: 0 } in Casablanca, Glacier, Kingston, Pamplona.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactBoneId: 'UInt32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		uint ImpactBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactRayOffset: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -0.05 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float ImpactRayOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactId: 'Int32' in Casablanca, Glacier, Kingston, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Pamplona.<br/>
		/// </remarks>
		int ImpactId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveWithBoneDuration: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float MoveWithBoneDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComputeVelocityForBone: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string ComputeVelocityForBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComputeVelocityForBoneId: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int ComputeVelocityForBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactName: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string ImpactName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
