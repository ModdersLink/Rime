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
	/// LogitechLEDConstantBitmapEffectEntityData, declared in Casablanca, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface ILogitechLEDConstantBitmapEffectEntityData :
		IEntityData
	{
		/// <remarks>
		/// ColorArray: 'KeyboardIndexColor[]' in Casablanca, Glacier, Kingston, Morrison.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		IList<IKeyboardIndexColor> ColorArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundColor: 'Vec3' in Casablanca, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Morrison, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Morrison, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 BackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
