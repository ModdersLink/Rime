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
	/// ParticipatingMediaVolumeFixed, declared in Beyond, Excalibur, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Morrison.<br/>
	/// </remarks>
	public interface IParticipatingMediaVolumeFixed
	{
		/// <remarks>
		/// ParticipatingMedia: 'ParticipatingMedia' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Morrison.<br/>
		/// Default: { Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, SpecificationMode: 0, Exctinction: 0.0, Phase: 0.0, Absorption: 0.0 } in Beyond, Excalibur, { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, BackgroundOcclusionScale: 1.0, Phase: 0.0, Exctinction: 0.0, Absorption: 0.0, SpecificationMode: 0 } in Morrison.<br/>
		/// </remarks>
		IParticipatingMedia ParticipatingMedia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityTexture: 'TextureBaseAsset' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		ITextureBaseAsset? DensityTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeFadeType: 'ParticipatingMediaEdgeFadeType' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		ParticipatingMediaEdgeFadeType EdgeFadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
