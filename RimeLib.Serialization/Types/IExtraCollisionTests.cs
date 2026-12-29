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
	/// ExtraCollisionTests, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IExtraCollisionTests
	{
		/// <remarks>
		/// StartOffset: 'Vec3' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 StartOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionTestOffset: 'Vec3' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska, { X: 0.0, Y: 0.0, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 CollisionTestOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraCollisionTestsCount: 'Int32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		int ExtraCollisionTestsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
