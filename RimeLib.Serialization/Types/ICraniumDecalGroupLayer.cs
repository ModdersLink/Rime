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
	/// CraniumDecalGroupLayer, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumDecalGroupLayer
	{
		/// <remarks>
		/// Adjustments: 'CraniumCommonAdjustments' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Recolor: { RecolorTertiary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorPrimary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorSecondary: { x: 1.0, y: 1.0, z: 1.0 } }, Transform: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 }, HSL: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } } in FC25, { Recolor: { RecolorTertiary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorPrimary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorSecondary: { x: 1.0, y: 1.0, z: 1.0 } }, HSL: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } } in FC26.<br/>
		/// </remarks>
		ICraniumCommonAdjustments Adjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Decal: 'CraniumDecal' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDecal? Decal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendAdjustments: 'CraniumBlendAdjustments' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ColorMapCustomBlendDesc: { BlendOpAlpha: 0, DestBlendAlpha: 1, BlendOp: 0, SrcBlend: 4, DestBlend: 5, SrcBlendAlpha: 1 }, ColorMapRecolorMode: 0, ColorMapBlendMode: 0, ColorOpacity: 1.0, NormalOpacity: 1.0, HeightUvOffset: 0.0, HeightExtrusion: 0.0, NormalMapBlendMode: 0, Opacity: 1.0, CoeffOpacity: 1.0, CoeffMapBlendMode: 0, HeightMapBlendMode: 0, HeightOpacity: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumBlendAdjustments BlendAdjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'CraniumTransform2D' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 } in FC26.<br/>
		/// </remarks>
		ICraniumTransform2D Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
