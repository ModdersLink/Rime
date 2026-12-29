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
	/// MaterialSurfaceSoundSettings, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IMaterialSurfaceSoundSettings :
		IMaterialPropertyLicenseeSoundData,
		IMaterialPropertySoundSetting
	{
		/// <summary>
		/// The type of MaterialSurfaceSoundSettings.TireSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Excalibur, Roboto.<br/>
		/// ISoundAsset?: 'SoundAsset' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union TireSoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <summary>
		/// The type of MaterialSurfaceSoundSettings.WetTireSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Excalibur, Roboto.<br/>
		/// ISoundAsset?: 'SoundAsset' from Genesis.<br/>
		/// </remarks>
		public union WetTireSoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <summary>
		/// The type of MaterialSurfaceSoundSettings.RimSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Excalibur, Roboto.<br/>
		/// ISoundAsset?: 'SoundAsset' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union RimSoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <summary>
		/// The type of MaterialSurfaceSoundSettings.DebrisSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Excalibur, Roboto.<br/>
		/// ISoundAsset?: 'SoundAsset' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union DebrisSoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <remarks>
		/// ReflectionProperties: 'MaterialReflectionProperties' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IMaterialReflectionProperties? ReflectionProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TireSound: 'LegacyBaseSoundAsset' in Excalibur, Roboto, 'SoundAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		TireSoundUnion TireSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WetTireSound: 'LegacyBaseSoundAsset' in Excalibur, Roboto, 'SoundAsset' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		WetTireSoundUnion WetTireSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimSound: 'LegacyBaseSoundAsset' in Excalibur, Roboto, 'SoundAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		RimSoundUnion RimSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebrisSound: 'LegacyBaseSoundAsset' in Excalibur, Roboto, 'SoundAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		DebrisSoundUnion DebrisSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceRoughness: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SurfaceRoughness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionSoundSourceType: 'Int32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		int CollisionSoundSourceType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTransitionSound: 'Int32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		int SurfaceTransitionSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceModulationFrequency: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 5.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SurfaceModulationFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceTransitionClass: 'Int32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		int SurfaceTransitionClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeMaterialSoundId: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: -1.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float ScrapeMaterialSoundId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassByType: 'ReflectionPassByType' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0 in Genesis, Jupiter.<br/>
		/// </remarks>
		ReflectionPassByType PassByType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingIndex: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float LandingIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layers: 'MaterialPropertyLayerSettings[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IMaterialPropertyLayerSettings?> Layers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
