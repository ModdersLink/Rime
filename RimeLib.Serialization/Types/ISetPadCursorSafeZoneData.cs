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
	/// SetPadCursorSafeZoneData, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISetPadCursorSafeZoneData :
		IEntityData
	{
		/// <remarks>
		/// SafeZoneRect: 'Vec4' in Dingo, Dingo_1.0.32.5, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | Homogeneous | LayoutImmutable in Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Dingo, Madden25, Morrison, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IVec4 SafeZoneRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
