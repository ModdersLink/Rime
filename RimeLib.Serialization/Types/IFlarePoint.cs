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
	/// FlarePoint, declared in Genesis, Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, Glacier, Kingston, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IFlarePoint
	{
		/// <remarks>
		/// Position: 'Vec3' in Genesis, Glacier, Kingston, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Kingston, Roboto, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Roboto, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in Genesis, Glacier, Kingston, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Kingston, Roboto, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Roboto, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'Int32' in Genesis, Glacier, Kingston, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Kingston, Roboto, Blittable in Glacier.<br/>
		/// Default: 0 in Genesis, Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		int Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
