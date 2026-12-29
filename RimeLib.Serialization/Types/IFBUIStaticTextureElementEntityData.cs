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
	/// FBUIStaticTextureElementEntityData, declared in Contact, Incom, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IFBUIStaticTextureElementEntityData :
		IUIElementEntityData
	{
		/// <remarks>
		/// UvRect: 'Vec4' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IVec4 UvRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'UIAutoMappedTexture' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: none in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: { TextureRef: null, Id: 0 } in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		IUIAutoMappedTexture Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddressU: 'TextureAddress' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: 2 in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		TextureAddress AddressU
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddressV: 'TextureAddress' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: 2 in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		TextureAddress AddressV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
