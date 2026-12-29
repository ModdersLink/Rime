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
	/// FrameInterpolatedTransformData, declared in Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IFrameInterpolatedTransformData :
		IEntityData
	{
		/// <remarks>
		/// In: 'LinearTransform' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
