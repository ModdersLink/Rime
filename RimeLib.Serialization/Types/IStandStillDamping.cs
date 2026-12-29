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
	/// StandStillDamping, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IStandStillDamping
	{
		/// <remarks>
		/// LinearDamping: 'Vec3' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 150.0, y: 150.0, z: 150.0 } in Casablanca, { X: 150.0, Y: 150.0, Z: 150.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 LinearDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearCutOff: 'Vec3' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 0.1, y: 0.01, z: 0.1 } in Casablanca, { X: 0.1, Y: 0.01, Z: 0.1 } in Kingston.<br/>
		/// </remarks>
		IVec3 LinearCutOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularDamping: 'Vec3' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 0.1, y: 10.0, z: 0.1 } in Casablanca, { X: 0.1, Y: 10.0, Z: 0.1 } in Kingston.<br/>
		/// </remarks>
		IVec3 AngularDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularCutOff: 'Vec3' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: { x: 0.1, y: 1.0, z: 0.1 } in Casablanca, { X: 0.1, Y: 1.0, Z: 0.1 } in Kingston.<br/>
		/// </remarks>
		IVec3 AngularCutOff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearLimit: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float LinearLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularLimit: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 6.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float AngularLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDamping: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
