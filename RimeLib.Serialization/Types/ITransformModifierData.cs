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
	/// TransformModifierData, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ITransformModifierData :
		IDataContainer
	{
		/// <remarks>
		/// RandomTimingToApply: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 10.0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		float RandomTimingToApply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationAxis: 'RotationAxis' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		RotationAxis RotationAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationAxisVec: 'Vec3' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Pamplona, Tunguska, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 RotationAxisVec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
