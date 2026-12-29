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
	/// HSVToRGBEntityData, declared in Contact, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IHSVToRGBEntityData :
		IEntityData,
		IColorSpaceConversionBaseEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HSV: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 HSV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
