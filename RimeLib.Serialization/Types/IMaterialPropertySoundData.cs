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
	/// MaterialPropertySoundData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMaterialPropertySoundData :
		IPhysicsMaterialRelationPropertyData,
		IMaterialPropertySoundDataBase
	{
		/// <summary>
		/// The type of MaterialPropertySoundData.ImpactSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Beyond, Excalibur, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ImpactSoundUnion(IAsset?, ISoundAsset?, ILegacyBaseSoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of MaterialPropertySoundData.ScrapeSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Beyond, Excalibur, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ScrapeSoundUnion(IAsset?, ISoundAsset?, ILegacyBaseSoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of MaterialPropertySoundData.SoldierSettings, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMaterialSoldierSoundSettings?: 'MaterialSoldierSoundSettings' from Casablanca, DAI, Havana, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IMaterialPropertySoundSetting?: 'MaterialPropertySoundSetting' from Genesis, Jupiter.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union SoldierSettingsUnion(IMaterialSoldierSoundSettings?, IMaterialPropertySoundSetting?, IDataContainer?);

		/// <remarks>
		/// ImpactSound: 'Asset' in Beyond, Excalibur, Morrison, 'SoundAsset' in Casablanca, Contact, DAI, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'LegacyBaseSoundAsset' in Kingston, PVZGW3, Roboto, Talladega, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ImpactSoundUnion ImpactSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseeSoundData: 'MaterialPropertyLicenseeSoundData' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		new IMaterialPropertyLicenseeSoundData? LicenseeSoundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeSound: 'Asset' in Beyond, Excalibur, Morrison, 'SoundAsset' in Casablanca, Contact, DAI, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'LegacyBaseSoundAsset' in Kingston, PVZGW3, Roboto, Talladega, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ScrapeSoundUnion ScrapeSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactSoundStartEvent: 'AudioPatchInterfaceEventParameterData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? ImpactSoundStartEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeSoundStartEvent: 'AudioPatchInterfaceEventParameterData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? ScrapeSoundStartEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeLength: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.1 in Beyond, Contact, 1.0 in Casablanca, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ScrapeLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Softness: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float Softness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialSoundId: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Venice, Walrus, Warsaw, 0.0 in Casablanca, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float MaterialSoundId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumSpeed: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 0.1 in Beyond, Contact.<br/>
		/// </remarks>
		float MinimumSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumScrapeTime: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 0.1 in Beyond, Contact.<br/>
		/// </remarks>
		float MinimumScrapeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierSettings: 'MaterialSoldierSoundSettings' in Casablanca, DAI, Havana, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'MaterialPropertySoundSetting' in Genesis, Jupiter, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, DAI, Genesis, Havana, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SoldierSettingsUnion SoldierSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Absorption: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float Absorption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcff7682c: 'SoundAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ISoundAsset? _field_0xcff7682c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x66c20b65: 'AudioPatchInterfaceEventParameterData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? _field_0x66c20b65
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb7b085bf: 'SoundAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ISoundAsset? _field_0xb7b085bf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfccf08fe: 'AudioPatchInterfaceEventParameterData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? _field_0xfccf08fe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4cf2f41c: 'AudioPatchInterfaceEventParameterData' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? _field_0x4cf2f41c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x34cfc353: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		float _field_0x34cfc353
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeSoundStopEvent: 'AudioPatchInterfaceEventParameterData' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? ScrapeSoundStopEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialVehicleTireSoundId: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1.0 in Havana.<br/>
		/// </remarks>
		float MaterialVehicleTireSoundId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierOverrides: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> SoldierOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioOffRoad: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float AudioOffRoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeConfiguration: 'SoundConfigurationAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ISoundConfigurationAsset? ScrapeConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReflectionConfiguration: 'ReflectionConfigurationAsset' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IReflectionConfigurationAsset? ReflectionConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockImpact: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool LockImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactEffect: 'EffectBlueprint' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IEffectBlueprint? ImpactEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
