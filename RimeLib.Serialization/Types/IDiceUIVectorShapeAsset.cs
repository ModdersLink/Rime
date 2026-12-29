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
	/// DiceUIVectorShapeAsset, declared in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IDiceUIVectorShapeAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Shapes: 'DiceUIVectorShape[]' in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IDiceUIVectorShape> Shapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutRect: 'Vec4' in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 256.0, w: 256.0 } in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark, { X: 0.0, Y: 0.0, Z: 256.0, w: 256.0 } in Kingston.<br/>
		/// </remarks>
		IVec4 LayoutRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
