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
	/// EmitterEntityData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IEmitterEntityData :
		IEmitterChildEffectEntityData,
		IChildEffectEntityData,
		IEffectEntityData
	{
		/// <summary>
		/// The type of EmitterEntityData.Emitter, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEmitterBaseAsset?: 'EmitterBaseAsset' from Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IEmitterAsset?: 'EmitterAsset' from Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IEmitterDocument?: 'EmitterDocument' from PVZGW2.<br/>
		/// </remarks>
		public union EmitterUnion(IEmitterBaseAsset?, IEmitterAsset?, IDataContainer?, IEmitterDocument?);

		/// <summary>
		/// The type of EmitterEntityData.SpawnProbability, which differs between games.
		/// </summary>
		/// <remarks>
		/// IQualityScalableFloat: 'QualityScalableFloat' from Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// float: 'Float32' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union SpawnProbabilityUnion(IQualityScalableFloat, float);

		/// <remarks>
		/// PropertyIdLookupTable: 'PropertyIdLookup[]' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IPropertyIdLookup> PropertyIdLookupTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Emitter: 'EmitterBaseAsset' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'EmitterAsset' in Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW, 'EmitterDocument' in PVZGW2.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		EmitterUnion Emitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterTags: 'EmitterTag[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IEmitterTag?> EmitterTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawOrderSlot: 'UInt8' in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 128 in Casablanca, Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		new byte DrawOrderSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultLightProbe: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool UseDefaultLightProbe
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerOnly: 'Boolean' in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool LocalPlayerOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProbability: 'QualityScalableFloat' in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, 1.0 in NFS12, Venice.<br/>
		/// </remarks>
		new SpawnProbabilityUnion SpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNearbyInstanceCount: 'UInt32' in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0 in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		new uint MaxNearbyInstanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearbyRadius: 'Float32' in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 1.0 in Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		new float NearbyRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStart: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		new bool AutoStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMirrored: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsMirrored
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToId: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int AttachToId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDelayRandomness: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.0 in Genesis.<br/>
		/// </remarks>
		new float StartDelayRandomness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatCount: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		new uint RepeatCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiOrNonLocalPlayerOnly: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: false in Genesis, Jupiter.<br/>
		/// </remarks>
		bool AiOrNonLocalPlayerOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sound: 'SoundAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISoundAsset? Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundCullDistance: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Incom.<br/>
		/// </remarks>
		IQualityScalableFloat SoundCullDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSoundInstanceCount: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint MaxSoundInstanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultStopEvent: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool UseDefaultStopEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillWhenCulled: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		new bool KillWhenCulled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepAliveWhenDead: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		new bool KeepAliveWhenDead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardAssociations: 'ParameterBlackboardAssociation[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		new IList<IParameterBlackboardAssociation?> BlackboardAssociations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
