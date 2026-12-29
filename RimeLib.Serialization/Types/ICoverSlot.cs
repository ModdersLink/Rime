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
	/// CoverSlot, declared in Casablanca, Incom, MOHW, Tunguska, Venice, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, ValueType in MOHW, Venice, Blittable | ValueType in Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface ICoverSlot
	{
		/// <remarks>
		/// Position: 'Vec3' in Casablanca, Incom, MOHW, Tunguska, Venice, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, MOHW, Tunguska, Venice, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Venice, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
