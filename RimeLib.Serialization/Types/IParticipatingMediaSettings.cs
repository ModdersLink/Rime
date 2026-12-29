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
	/// ParticipatingMediaSettings, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IParticipatingMediaSettings :
		IDataContainer
	{
		/// <summary>
		/// The type of ParticipatingMediaSettings.DrawDebugVolumetricParticipatingMediaVolume, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// _type_0x5fa8d6ff: '_type_0x5fa8d6ff' from Dingo_1.0.32.5.<br/>
		/// _type_0x7ff9861a: '_type_0x7ff9861a' from Glacier.<br/>
		/// </remarks>
		public union DrawDebugVolumetricParticipatingMediaVolumeUnion(bool, _type_0x5fa8d6ff, _type_0x7ff9861a);

		/// <remarks>
		/// VolumetricEmitterVoxelizationMode: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint VolumetricEmitterVoxelizationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLightCastVolumetricLevel: 'QualityLevel' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		QualityLevel LocalLightCastVolumetricLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugSunVolumetricShadowMaps: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint DrawDebugSunVolumetricShadowMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PunctualLightCastVolumetricShadowmapEnableLevel: 'QualityLevel' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		QualityLevel PunctualLightCastVolumetricShadowmapEnableLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricEmitterVoxelCascadeExtinctionScale: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float VolumetricEmitterVoxelCascadeExtinctionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricExtinction: 'UInt32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint DrawDebugVolumetricExtinction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaLightCastVolumetricShadowmapEnableLevel: 'QualityLevel' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		QualityLevel AreaLightCastVolumetricShadowmapEnableLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricExtinctionScale: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float DrawDebugVolumetricExtinctionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParticipatingMediaQuality: 'QualityLevel' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		QualityLevel ParticipatingMediaQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceVolumetricShadowsOnAreaLights: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable | Homogeneous in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool ForceVolumetricShadowsOnAreaLights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricParticipatingMediaTemporalFilter: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool DrawDebugVolumetricParticipatingMediaTemporalFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricShadowMaps: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool DrawDebugVolumetricShadowMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricVoxelizedEmitter: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool DrawDebugVolumetricVoxelizedEmitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricCascadedVolumes: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool DrawDebugVolumetricCascadedVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricEmitterVoxelizationEnable: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, false in Glacier.<br/>
		/// </remarks>
		bool VolumetricEmitterVoxelizationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaLightCullEnable: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricParticipatingMediaLightCullEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricShadowmapAccumulateCsEnable: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricShadowmapAccumulateCsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricRenderingEnable: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricRenderingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricInfo: 'Boolean' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		bool DrawDebugVolumetricInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricExtinctionCascadeLockView: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricExtinctionCascadeLockView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaAnisotropyEnable: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricParticipatingMediaAnisotropyEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaVolumeCull: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricParticipatingMediaVolumeCull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PmGraphDrawExclusionVolumeStats: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool PmGraphDrawExclusionVolumeStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceVolumetricShadowsOnPunctualLights: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, Blittable | Homogeneous in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool ForceVolumetricShadowsOnPunctualLights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaLockView: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricParticipatingMediaLockView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugSliceDistribution: 'Boolean' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		bool DrawDebugSliceDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugVolumetricParticipatingMediaVolume: 'Boolean' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, '_type_0x5fa8d6ff' in Dingo_1.0.32.5, '_type_0x7ff9861a' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, 0 in Glacier.<br/>
		/// </remarks>
		DrawDebugVolumetricParticipatingMediaVolumeUnion DrawDebugVolumetricParticipatingMediaVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaTemporalIntegration: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricParticipatingMediaTemporalIntegration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumetricParticipatingMediaVolumeTextureEnable: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool VolumetricParticipatingMediaVolumeTextureEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x62004f47: 'QualityLevel' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		QualityLevel _field_0x62004f47
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4d0c0589: '_type_0x413ce813' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		_type_0x413ce813 _field_0x4d0c0589
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2b65c75f: 'QualityLevel' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		QualityLevel _field_0x2b65c75f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteropMode: 'ParticipatingMediaInteropMode' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ParticipatingMediaInteropMode InteropMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x72faac98: 'QualityLevel' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		QualityLevel _field_0x72faac98
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x13fde446: 'QualityLevel' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		QualityLevel _field_0x13fde446
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2117b0c3: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		float _field_0x2117b0c3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaf088c11: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		uint _field_0xaf088c11
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0795f8d9: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		uint _field_0x0795f8d9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa075bfe3: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		uint _field_0xa075bfe3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf1366bdc: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		float _field_0xf1366bdc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x86975f21: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x86975f21
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x092d9261: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x092d9261
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3703574d: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// </remarks>
		bool _field_0x3703574d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x496a4311: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x496a4311
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc9272037: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0xc9272037
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x88b3e516: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x88b3e516
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x215c67a7: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x215c67a7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8d69ab8c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x8d69ab8c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xeb3778a9: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0xeb3778a9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x80a12731: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x80a12731
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9d3dcc92: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x9d3dcc92
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7faa3755: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x7faa3755
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3db26506: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x3db26506
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x70fe593f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x70fe593f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0079a175: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable | Homogeneous in Dingo.<br/>
		/// </remarks>
		bool _field_0x0079a175
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa0fc3d4f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0xa0fc3d4f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa0ae87c1: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0xa0ae87c1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5a62b3c5: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x5a62b3c5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x37da2cb9: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x37da2cb9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x66dcfb34: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		bool _field_0x66dcfb34
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecoupleLightTiles: 'Boolean' in Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool DecoupleLightTiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb7493188: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xb7493188
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxResolutionScale: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 4 in Morrison.<br/>
		/// </remarks>
		uint MaxResolutionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedResolution: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 3840 in Morrison.<br/>
		/// </remarks>
		uint ExpectedResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
