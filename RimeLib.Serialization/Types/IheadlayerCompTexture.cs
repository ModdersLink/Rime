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
	/// headlayerCompTexture, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IheadlayerCompTexture :
		IAsset
	{
		/// <remarks>
		/// HSV: 'headlayercomp_hsv' in Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Madden25, Madden26.<br/>
		/// Default: { hsv_B: { x: 0.0, y: 0.0, z: 0.0 }, hsv_G: { x: 0.0, y: 0.0, z: 0.0 }, complexion_hsv: { x: 0.0, y: 0.0, z: 0.0 }, hsv_A: { x: 0.0, y: 0.0, z: 0.0 }, hsv_R: { x: 0.0, y: 0.0, z: 0.0 } } in Madden25, Madden26.<br/>
		/// </remarks>
		Iheadlayercomp_hsv HSV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialHair: 'headlayercomp_hair' in Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Madden25, Madden26.<br/>
		/// Default: { EyeBrowTipColor: { x: 0.0, y: 0.0, z: 0.0 }, EyeBrowRootColor: { x: 0.0, y: 0.0, z: 0.0 }, eyeOcclusion: 0.5, eyeReflection: 0.5, eyeSmoothness: 0.5, eyeNormalIntensity: 0.5 } in Madden25, Madden26.<br/>
		/// </remarks>
		Iheadlayercomp_hair FacialHair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// textures: 'headlayercomp_textures' in Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Exposed in Madden25, Madden26.<br/>
		/// Default: { EyebrowColorTexture: null, Color: null, TintMaskTexture: null, TileMaskTexture: null, EyebrowNormalTexture: null, NormalTexture: null, RSC_AO: null, TilingTexture: null } in Madden25, Madden26.<br/>
		/// </remarks>
		Iheadlayercomp_textures textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tile_surf_Refl: 'headlayercomp_Param' in Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Madden25, Madden26.<br/>
		/// Default: { surface: { cavityOcclusion: 0.35, skinSmoothness: 0.9, skinReflectance: 0.5, complexion_levels_out_black: 0.0, skinNormal: 0.5, cavityReflectance: 0.35, complexion_levels_in_white: 1.0, complexion_levels_in_midtones: 0.5, complexion_levels_out_white: 1.0, SkinColorDetail: 0.15, skinOcclusion: 0.6, complexion_levels_in_black: 0.0 }, tile: { tileReflectance: 0.75, tileScale: 45.0, tileOcclusion: 0.5, tileNormal: 1.0 } } in Madden25, { surface: { cavityOcclusion: 0.35, skinSmoothness: 5.231531e-06, skinReflectance: -1.3633272e+36, complexion_levels_out_black: 0.0, skinNormal: 0.5, cavityReflectance: 0.35, complexion_levels_in_white: 1.0, complexion_levels_in_midtones: 0.5, complexion_levels_out_white: 1.0, SkinColorDetail: 0.15, skinOcclusion: 0.6, complexion_levels_in_black: 0.0 }, tile: { tileReflectance: 0.75, tileScale: 45.0, tileOcclusion: 0.5, tileNormal: 1.0 } } in Madden26.<br/>
		/// </remarks>
		Iheadlayercomp_Param Tile_surf_Refl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
