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
	/// CryoBaseCompositeLayer, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICryoBaseCompositeLayer :
		IAsset
	{
		/// <summary>
		/// The type of CryoBaseCompositeLayer.Levels, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICryoAdjustmentLevels: 'CryoAdjustmentLevels' from FC25, FC26, Madden26.<br/>
		/// ICroyoAdjustmentLevels: 'CroyoAdjustmentLevels' from Madden25.<br/>
		/// </remarks>
		public union LevelsUnion(ICryoAdjustmentLevels, ICroyoAdjustmentLevels);

		/// <summary>
		/// The type of CryoBaseCompositeLayer.HueSaturationLightness, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICryoAdjustmentHSL: 'CryoAdjustmentHSL' from FC25, FC26, Madden26.<br/>
		/// ICroyoAdjustmentHSL: 'CroyoAdjustmentHSL' from Madden25.<br/>
		/// </remarks>
		public union HueSaturationLightnessUnion(ICryoAdjustmentHSL, ICroyoAdjustmentHSL);

		/// <remarks>
		/// MaskTextureName: 'CString' in FC25.<br/>
		/// Flags: LayoutImmutable in FC25.<br/>
		/// Default: "" in FC25.<br/>
		/// </remarks>
		string MaskTextureName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'CString[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<string> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendDesc: 'CryoBlendDesc' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { BackbufferSwizzleMask: { SwizzleA: 3, SwizzleR: 0, SwizzleG: 1, SwizzleB: 2 }, TextureSwizzleMask: { SwizzleA: 3, SwizzleR: 0, SwizzleG: 1, SwizzleB: 2 }, BlendMode: 1, DestBlendAlpha: 1, BlendOpAlpha: 0, SrcBlend: 4, BlendOp: 0, DestBlend: 5, SrcBlendAlpha: 1, ColorWriteGreenEnable: true, ColorWriteBlueEnable: true, ColorWriteAlphaEnable: true, ColorWriteRedEnable: true } in FC25, Madden26, { SrcBlendAlpha: 1, BlendMode: 1, DestBlendAlpha: 1, SrcBlend: 4, DestBlend: 5, BlendOp: 0, BlendOpAlpha: 0, ColorWriteBlueEnable: true, ColorWriteGreenEnable: true, ColorWriteAlphaEnable: true, ColorWriteRedEnable: true } in Madden25.<br/>
		/// </remarks>
		ICryoBlendDesc BlendDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Levels: 'CryoAdjustmentLevels' in FC25, FC26, Madden26, 'CroyoAdjustmentLevels' in Madden25.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { OutWhitePoint: 1.0, OutBlackPoint: 0.0, InBlackPoint: 0.0, InWhitePoint: 1.0, InMidTone: 1.0 } in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		LevelsUnion Levels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HueSaturationLightness: 'CryoAdjustmentHSL' in FC25, FC26, Madden26, 'CroyoAdjustmentHSL' in Madden25.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25, Madden26, { Lightness: 0.0, Hue: 0.0, Saturation: 0.0 } in Madden25.<br/>
		/// </remarks>
		HueSaturationLightnessUnion HueSaturationLightness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RChannelHSL: 'CryoAdjustmentHSL' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25.<br/>
		/// </remarks>
		ICryoAdjustmentHSL RChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AChannelHSL: 'CryoAdjustmentHSL' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25.<br/>
		/// </remarks>
		ICryoAdjustmentHSL AChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BChannelHSL: 'CryoAdjustmentHSL' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25.<br/>
		/// </remarks>
		ICryoAdjustmentHSL BChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GChannelHSL: 'CryoAdjustmentHSL' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Lightness: 0.5, Hue: 0.5, Saturation: 0.5 } in FC25.<br/>
		/// </remarks>
		ICryoAdjustmentHSL GChannelHSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Vec2' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0 } in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AspectRatio: 'Vec2' in FC25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0 } in FC25, Madden26.<br/>
		/// </remarks>
		IVec2 AspectRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translation: 'Vec2' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'Float32' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		float Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureFilter: 'TextureFilter' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: 4 in FC25, Madden26.<br/>
		/// </remarks>
		TextureFilter TextureFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskMode: 'CryoTextureMaskMode' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		CryoTextureMaskMode MaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegacyTranslatorMode: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: false in FC25.<br/>
		/// </remarks>
		bool LegacyTranslatorMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapPositiveXCoords: 'Boolean' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: false in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		bool WrapPositiveXCoords
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapNegativeYCoords: 'Boolean' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: false in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		bool WrapNegativeYCoords
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapNegativeXCoords: 'Boolean' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: false in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		bool WrapNegativeXCoords
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WrapPositiveYCoords: 'Boolean' in FC25, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in Madden26.<br/>
		/// Default: false in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		bool WrapPositiveYCoords
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryMaskAssetName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		string PrimaryMaskAssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryMaskAssetName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		string SecondaryMaskAssetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryMaskSwizzle: 'CryoTextureSwizzleMask' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		ICryoTextureSwizzleMask SecondaryMaskSwizzle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryMaskSwizzle: 'CryoTextureSwizzleMask' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		ICryoTextureSwizzleMask PrimaryMaskSwizzle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryMaskMode: 'CryoTextureMaskMode' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		CryoTextureMaskMode SecondaryMaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlphaCutout: 'Float32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		float AlphaCutout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryMaskMode: 'CryoTextureMaskMode' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		CryoTextureMaskMode PrimaryMaskMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
