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
	/// BFUILegacyScreenRenderTargetEntityData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// Default of BFUILegacyScreenEntityData.RenderPass: 0 in Kingston.<br/>
	/// </remarks>
	public interface IBFUILegacyScreenRenderTargetEntityData :
		IBFUILegacyScreenEntityData
	{
		/// <remarks>
		/// RenderTarget: 'RenderTextureAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IRenderTextureAsset? RenderTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
