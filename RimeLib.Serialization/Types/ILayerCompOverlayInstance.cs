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
	/// LayerCompOverlayInstance, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILayerCompOverlayInstance
	{
		/// <remarks>
		/// textures: 'LayerCompMaps' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { colorTexture: null, layoutTexture: null, rsmTexture: null, normalTexture: null, assetResolveRuleType: 2, hasAO: false, isMask: false } in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompMaps textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// tint: 'LayerCompTint' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { colorR: null, colorG: null, colorB: null, TintMode: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompTint tint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// rsm: 'LayerCompTextureSurfaceParams' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { rsmB: null, rsmR: null, rsmG: null } in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompTextureSurfaceParams rsm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// info: 'LayerCompInfo' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { label: "", slot: null } in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompInfo info
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// overlay_transform: 'LayerCompTransform' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompTransform? overlay_transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// label: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// overlay_blend: 'LayerCompBlend' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { ColorBlendMode: 0, occBlend: 1.0, colorBlend: 1.0, normalBlend: 1.0, rsmBlend: 1.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		ILayerCompBlend overlay_blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
