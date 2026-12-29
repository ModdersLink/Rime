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
	/// ListedItem, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis.<br/>
	/// </remarks>
	public interface IListedItem
	{
		/// <remarks>
		/// Color: 'Vec3' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: -1.0, y: -1.0, z: -1.0 } in Genesis.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'Vec3' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: -1.0, y: -1.0, z: -1.0 } in Genesis.<br/>
		/// </remarks>
		IVec3 Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'ItemData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IItemData? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
