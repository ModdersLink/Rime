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
	/// ParticipatingMediaVolumeUniform, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IParticipatingMediaVolumeUniform
	{
		/// <remarks>
		/// ParticipatingMedia: 'ParticipatingMedia' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, Exctinction: 0.0, Absorption: 0.0, SpecificationMode: 0, Phase: 0.0 } in Dingo, { Emissive: { X: 0.0, Y: 0.0, Z: 0.0 }, Albedo: { X: 0.0, Y: 0.0, Z: 0.0 }, Scattering: { X: 0.0, Y: 0.0, Z: 0.0 }, Exctinction: 0.0, SpecificationMode: 0, Phase: 0.0, Absorption: 0.0, BackgroundOcclusionScale: 1.0 } in Dingo_1.0.32.5, { Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, SpecificationMode: 0, Exctinction: 0.0, Phase: 0.0, Absorption: 0.0 } in FC25, FC26, Madden25, Madden26, { Albedo: { X: 0.0, Y: 0.0, Z: 0.0 }, Scattering: { X: 0.0, Y: 0.0, Z: 0.0 }, Emissive: { X: 0.0, Y: 0.0, Z: 0.0 }, BackgroundOcclusionScale: 1.0, SpecificationMode: 0, Phase: 0.0, Absorption: 0.0, Exctinction: 0.0 } in Glacier.<br/>
		/// </remarks>
		IParticipatingMedia ParticipatingMedia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityTexture: 'TextureBaseAsset' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ITextureBaseAsset? DensityTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeFadeType: 'ParticipatingMediaEdgeFadeType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ParticipatingMediaEdgeFadeType EdgeFadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
