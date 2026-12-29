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
	/// BFUIResizeModeTextureSourceEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIResizeModeTextureSourceEntityData :
		IEntityData
	{
		/// <remarks>
		/// TextureSource: 'RimeTextureSource' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { UvRect: { X: 0.0, Y: 0.0, Z: 1.0, w: 1.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		IRimeTextureSource TextureSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'TextureBaseAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ITextureBaseAsset? Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResizeMode: 'BFUICroppedTextureResizeMode' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		BFUICroppedTextureResizeMode ResizeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAspectRatio: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float TargetAspectRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'RimeHorizontalContentAlignment' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		RimeHorizontalContentAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'RimeVerticalContentAlignment' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		RimeVerticalContentAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
