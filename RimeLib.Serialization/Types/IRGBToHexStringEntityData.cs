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
	/// RGBToHexStringEntityData, declared in Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison, Talladega.<br/>
	/// </remarks>
	public interface IRGBToHexStringEntityData :
		IEntityData
	{
		/// <remarks>
		/// ColorValue: 'ColorListValue' in Morrison, Talladega.<br/>
		/// Flags: none in Morrison, Talladega.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Talladega.<br/>
		/// </remarks>
		IColorListValue ColorValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RGB: 'Vec3' in Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison, Talladega.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Morrison, Talladega.<br/>
		/// </remarks>
		IVec3 RGB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Talladega.<br/>
		/// Default: 0 in Morrison, Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrependPoundSign: 'Boolean' in Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Talladega.<br/>
		/// Default: false in Morrison, Talladega.<br/>
		/// </remarks>
		bool PrependPoundSign
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputAsSrgbHex: 'Boolean' in Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Talladega.<br/>
		/// Default: true in Morrison, Talladega.<br/>
		/// </remarks>
		bool OutputAsSrgbHex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
