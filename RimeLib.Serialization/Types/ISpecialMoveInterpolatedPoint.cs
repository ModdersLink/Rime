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
	/// SpecialMoveInterpolatedPoint, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Havana, Tunguska, Warsaw, ValueType in MOHW, Venice.<br/>
	/// </remarks>
	public interface ISpecialMoveInterpolatedPoint
	{
		/// <remarks>
		/// Value: 'Vec3' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IVec3 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
