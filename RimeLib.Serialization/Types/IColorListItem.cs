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
	/// ColorListItem, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IColorListItem :
		ICircularListItem
	{
		/// <remarks>
		/// ItemColor: 'Vec3' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// </remarks>
		IVec3 ItemColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
