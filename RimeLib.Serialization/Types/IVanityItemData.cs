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
	/// VanityItemData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IVanityItemData :
		ICustomizationItemData
	{
		/// <remarks>
		/// UIColor: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 UIColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rarity: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		new uint Rarity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
