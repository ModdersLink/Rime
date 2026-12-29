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
	/// WSRenderToTextureUICppScreenData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// Default of UICppScreenData.ScreenLayoutWidth: 0.0 in Whiteshark.<br/>
	/// Default of UICppScreenData.ScreenLayoutHeight: 0.0 in Whiteshark.<br/>
	/// Default of UICppScreenData.LayoutWithSafeZone: false in Whiteshark.<br/>
	/// Default of UICppScreenData.IgnorePreferredRect: true in Whiteshark.<br/>
	/// </remarks>
	public interface IWSRenderToTextureUICppScreenData :
		IWSUICppScreenData
	{
		/// <remarks>
		/// TargetTextureAsset: 'RenderTextureAsset' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IRenderTextureAsset? TargetTextureAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureResolutionScale: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1.0 in Whiteshark.<br/>
		/// </remarks>
		float TextureResolutionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderAlways: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool RenderAlways
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearBeforeDrawing: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool ClearBeforeDrawing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
