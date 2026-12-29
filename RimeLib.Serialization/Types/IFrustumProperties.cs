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
	/// FrustumProperties, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IFrustumProperties :
		IShapeProperties
	{
		/// <remarks>
		/// Fov: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 45.0 in Casablanca.<br/>
		/// </remarks>
		float Fov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 45.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
