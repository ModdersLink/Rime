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
	/// UIMaskingWidgetEntityData, declared in Contact, DAI, Incom, Jupiter, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Incom, Jupiter, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IUIMaskingWidgetEntityData :
		IUIWidgetEntityData,
		IRaceUIWidgetEntityData
	{
		/// <remarks>
		/// MaskTextureId: 'CString' in Contact, DAI, Incom, Roboto, Walrus.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Incom, Roboto, Walrus.<br/>
		/// Default: "" in Contact, DAI, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		string MaskTextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskAlpha: 'Float32' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: 0.0 in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		float MaskAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertMask: 'Boolean' in Contact, Incom, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Roboto, Walrus.<br/>
		/// Default: false in Contact, Incom, Roboto, Walrus.<br/>
		/// </remarks>
		bool InvertMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskTextureAlphaThreshold: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float MaskTextureAlphaThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskTextureInvertAlphaThreshold: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool MaskTextureInvertAlphaThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundsRect: 'Vec4' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 256.0, w: 256.0 } in DAI.<br/>
		/// </remarks>
		IVec4 BoundsRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskTextureUVRect: 'Vec4' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in DAI.<br/>
		/// </remarks>
		IVec4 MaskTextureUVRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
