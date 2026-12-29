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
	/// LocalFogVolumeEntityData, declared in Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface ILocalFogVolumeEntityData :
		ILocalVolumetricEntityData
	{
		/// <remarks>
		/// ParticipatingMedia: 'ParticipatingMedia' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable in Contact, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { Scattering: { x: 0.0, y: 0.0, z: 0.0 }, Albedo: { x: 0.0, y: 0.0, z: 0.0 }, Emissive: { x: 0.0, y: 0.0, z: 0.0 }, SpecificationMode: 0, Absorption: 0.0, Exctinction: 0.0, Phase: 0.0 } in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IParticipatingMedia ParticipatingMedia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientLightingScale: 'Float32' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: 1.0 in Contact, Incom, Walrus.<br/>
		/// </remarks>
		float AmbientLightingScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityTexture: 'TextureBaseAsset' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? DensityTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Walrus.<br/>
		/// Default: true in Contact, Incom, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectLayers: 'UInt16' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		ushort ObjectLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
