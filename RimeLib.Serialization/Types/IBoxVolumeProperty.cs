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
	/// BoxVolumeProperty, declared in FC25, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IBoxVolumeProperty :
		IVolumeProperty
	{
		/// <remarks>
		/// Dimensions: 'Vec3' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IVec3 Dimensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
