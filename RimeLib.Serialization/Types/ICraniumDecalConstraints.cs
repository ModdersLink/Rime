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
	/// CraniumDecalConstraints, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumDecalConstraints :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Levels: 'CraniumAdjustmentLevelsRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OutWhitePoint: { OutWhitePointMin: 0.01, OutWhitePointMax: 1.0 }, OutBlackPoint: { OutBlackPointMin: 0.0, OutBlackPointMax: 1.0 }, InBlackPoint: { InBlackPointMin: 0.0, InBlackPointMax: 1.0 }, InWhitePoint: { InWhitePointMin: 0.0, InWhitePointMax: 1.0 }, InMidTone: { InMidToneMin: 0.01, InMidToneMax: 16.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumAdjustmentLevelsRange Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HSL: 'CraniumHSLRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: { LightnessMin: 0.0, LightnessMax: 1.0 }, Hue: { HueMin: 0.0, HueMax: 1.0 }, Saturation: { SaturationMin: 0.0, SaturationMax: 1.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHSLRange HSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'CraniumScaleRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ScaleDefault: { x: 1.0, y: 1.0 }, ScaleMin: { x: 0.0001, y: 0.0001 }, ScaleMax: { x: 100.0001, y: 100.0001 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumScaleRange Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translation: 'CraniumTranslationRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { TranslationMin: { x: -2.0, y: -2.0 }, TranslationMax: { x: 2.0, y: 2.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumTranslationRange Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Heightmap: 'CraniumHeightmapRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Extrusion: { ExtrusionMin: -1.0, ExtrusionMax: 1.0 }, TexelOffset: { TexelOffsetMin: -8.0, TexelOffsetMax: 8.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumHeightmapRange Heightmap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightOpacity: 'CraniumOpacityRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OpacityDefault: 1.0, OpacityMin: 0.0, OpacityMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumOpacityRange HeightOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalOpacity: 'CraniumOpacityRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OpacityDefault: 1.0, OpacityMin: 0.0, OpacityMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumOpacityRange NormalOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialOpacity: 'CraniumOpacityRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OpacityDefault: 1.0, OpacityMin: 0.0, OpacityMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumOpacityRange MaterialOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Smoothness: 'CraniumSmoothnessRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { SmoothnessDefault: 0.5, SmoothnessMin: 0.0, SmoothnessMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumSmoothnessRange Smoothness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reflectance: 'CraniumReflectanceRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { ReflectanceDefault: 0.5, ReflectanceMin: 0.0, ReflectanceMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumReflectanceRange Reflectance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorOpacity: 'CraniumOpacityRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { OpacityDefault: 1.0, OpacityMin: 0.0, OpacityMax: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumOpacityRange ColorOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'CraniumRotationRange' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { RotationMin: -360.0, RotationMax: 360.0 } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumRotationRange Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapParams: 'CraniumWrapParams' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { WrapPositiveYCoords: false, WrapNegativeXCoords: false, WrapPositiveXCoords: false, WrapNegativeYCoords: false } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumWrapParams WrapParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalOpacityUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool NormalOpacityUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupEditingEnabled: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool GroupEditingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool ScaleUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool RotationUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelsUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool LevelsUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedTextureTransform: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool FixedTextureTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightOpacityUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool HeightOpacityUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmoothnessUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool SmoothnessUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightMapUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool HeightMapUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HSLUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool HSLUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorOpacityUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool ColorOpacityUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReflectanceUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool ReflectanceUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslationUserAdjustable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool TranslationUserAdjustable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
