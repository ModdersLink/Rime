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
	/// KeyboardIndexColor, declared in Casablanca, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IKeyboardIndexColor
	{
		/// <remarks>
		/// color: 'Vec3' in Casablanca, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Morrison.<br/>
		/// </remarks>
		IVec3 color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// index: 'UInt32' in Casablanca, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Morrison.<br/>
		/// Default: 0 in Casablanca, Morrison.<br/>
		/// </remarks>
		uint index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
