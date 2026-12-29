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
	/// MaterialRelationSoundData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMaterialRelationSoundData :
		IPhysicsMaterialRelationPropertyData
	{
		/// <summary>
		/// The type of MaterialRelationSoundData.ScrapeImpactSoundEvent, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchInterfaceEventParameterData?: 'AudioPatchInterfaceEventParameterData' from Beyond, Excalibur, Morrison.<br/>
		/// IAudioGraphEvent?: 'AudioGraphEvent' from Casablanca, Incom, Kingston, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		public union ScrapeImpactSoundEventUnion(IAudioPatchInterfaceEventParameterData?, IAudioGraphEvent?);

		/// <summary>
		/// The type of MaterialRelationSoundData.ImpactSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Beyond, Excalibur, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ImpactSoundUnion(IAsset?, ISoundAsset?, ILegacyBaseSoundAsset?, IDataContainer?);

		/// <summary>
		/// The type of MaterialRelationSoundData.ImpactSoundEvent, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioPatchInterfaceEventParameterData?: 'AudioPatchInterfaceEventParameterData' from Beyond, Excalibur, Morrison.<br/>
		/// IAudioGraphEvent?: 'AudioGraphEvent' from Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union ImpactSoundEventUnion(IAudioPatchInterfaceEventParameterData?, IAudioGraphEvent?);

		/// <summary>
		/// The type of MaterialRelationSoundData.ScrapeSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAsset?: 'Asset' from Beyond, Excalibur, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Casablanca, Contact, DAI, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Madden25, Madden26, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ScrapeSoundUnion(IAsset?, ISoundAsset?, ILegacyBaseSoundAsset?, IDataContainer?);

		/// <remarks>
		/// ScrapeImpactSoundEvent: 'AudioPatchInterfaceEventParameterData' in Beyond, Excalibur, Morrison, 'AudioGraphEvent' in Casablanca, Incom, Kingston, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ScrapeImpactSoundEventUnion ScrapeImpactSoundEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// ImpactSoundEvent: 'AudioPatchInterfaceEventParameterData' in Beyond, Excalibur, Morrison, 'AudioGraphEvent' in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ImpactSoundEventUnion ImpactSoundEvent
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
		/// ImpactSoundStartEvent: 'AudioPatchInterfaceEventParameterData' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? ImpactSoundStartEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrapeSoundStartEvent: 'AudioPatchInterfaceEventParameterData' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAudioPatchInterfaceEventParameterData? ScrapeSoundStartEvent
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
		/// MinimumImpactSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.5 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MinimumImpactSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumImpactDistance: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 200.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaximumImpactDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactSound_1P_Generated: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ImpactSound_1P_Generated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactSound_3P_Generated: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ImpactSound_3P_Generated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundEffectOverrides: 'SoundEffectOverride[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<ISoundEffectOverride> SoundEffectOverrides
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
