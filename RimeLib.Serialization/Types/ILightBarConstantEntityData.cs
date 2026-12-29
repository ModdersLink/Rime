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
	/// LightBarConstantEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ILightBarConstantEntityData :
		ILightBarEntityData
	{
		/// <remarks>
		/// ConstantColor: 'Vec4' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { x: 255.0, y: 255.0, z: 255.0, w: 1.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec4 ConstantColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
