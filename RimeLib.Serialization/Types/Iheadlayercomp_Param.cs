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
	/// headlayercomp_Param, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface Iheadlayercomp_Param
	{
		/// <remarks>
		/// surface: 'headlayercomp_surface' in Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Madden25, Madden26.<br/>
		/// Default: { cavityOcclusion: 0.35, skinSmoothness: 0.9, skinReflectance: 0.5, complexion_levels_out_black: 0.0, skinNormal: 0.5, cavityReflectance: 0.35, complexion_levels_in_white: 1.0, complexion_levels_in_midtones: 0.5, complexion_levels_out_white: 1.0, SkinColorDetail: 0.15, skinOcclusion: 0.6, complexion_levels_in_black: 0.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		Iheadlayercomp_surface surface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// tile: 'headlayercomp_tileParam' in Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed in Madden25, Madden26.<br/>
		/// Default: { tileReflectance: 0.75, tileScale: 45.0, tileOcclusion: 0.5, tileNormal: 1.0 } in Madden25, Madden26.<br/>
		/// </remarks>
		Iheadlayercomp_tileParam tile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
