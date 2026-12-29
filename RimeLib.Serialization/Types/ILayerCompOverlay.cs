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
	/// LayerCompOverlay, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILayerCompOverlay :
		IAsset
	{
		/// <remarks>
		/// layer: 'LayerCompOverlayInstance' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { textures: { colorTexture: null, layoutTexture: null, rsmTexture: null, normalTexture: null, assetResolveRuleType: 2, hasAO: false, isMask: false }, tint: { colorR: null, colorG: null, colorB: null, TintMode: 0 }, rsm: { rsmB: null, rsmR: null, rsmG: null }, info: { label: "", slot: null }, overlay_transform: null, label: "", overlay_blend: { ColorBlendMode: 0, occBlend: 1.0, colorBlend: 1.0, normalBlend: 1.0, rsmBlend: 1.0 } } in Madden26.<br/>
		/// </remarks>
		ILayerCompOverlayInstance layer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
