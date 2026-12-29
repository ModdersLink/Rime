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
	/// UIElementBitmapEntityExData, declared in Contact, DAI, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Talladega.<br/>
	/// </remarks>
	public interface IUIElementBitmapEntityExData :
		IUIWidgetsElementEntityData,
		IUIElementBitmapEntityData
	{
		/// <remarks>
		/// UVRect: 'Vec4' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in Contact.<br/>
		/// </remarks>
		new IVec4 UVRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureId: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		new string TextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicTextureId: 'CString' in Contact, DAI, Talladega.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Talladega.<br/>
		/// Default: "" in Contact, DAI, Talladega.<br/>
		/// </remarks>
		string DynamicTextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureResource: 'UITextureResource' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IUITextureResource? TextureResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMode: 'UIBlendMode' in Contact, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Talladega.<br/>
		/// Default: 1 in Contact, Talladega.<br/>
		/// </remarks>
		new UIBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorRGB: 'Vec3' in DAI, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Talladega.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in DAI, Talladega.<br/>
		/// </remarks>
		IVec3 ColorRGB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UITextureAtlasResourcePath: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string UITextureAtlasResourcePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorAlpha: 'Float32' in DAI, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Talladega.<br/>
		/// Default: 1.0 in DAI, Talladega.<br/>
		/// </remarks>
		float ColorAlpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendType: 'UIElementBlendType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		new UIElementBlendType BlendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BitmapSize: 'Vec2' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec2 BitmapSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Colorize: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool Colorize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSetValues: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool UseSetValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
