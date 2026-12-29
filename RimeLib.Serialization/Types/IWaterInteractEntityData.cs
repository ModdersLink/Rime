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
	/// WaterInteractEntityData, declared in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
	/// </remarks>
	public interface IWaterInteractEntityData :
		IGamePhysicsEntityData
	{
		/// <summary>
		/// The type of WaterInteractEntityData.SimulationResolution, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Contact, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union SimulationResolutionUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of WaterInteractEntityData.InteractiveFoamSplatTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Contact.<br/>
		/// ITextureAsset?: 'TextureAsset' from DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		public union InteractiveFoamSplatTextureUnion(ITextureBaseAsset?, ITextureAsset?);

		/// <remarks>
		/// AmbientWaveSettings: 'AmbientWaveSettings' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { WindDistribution: { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 }, WaveAmplitude: 0.1, WindSpeed: 15.0, WindAngle: 10.0, MinWavelength: 0.0, LargeWaveReduction: 8.0, FoamHalfLife: 0.5, FoamThreshold: 0.5, FoamMaxValue: 1.0 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IAmbientWaveSettings AmbientWaveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailWaveSettings: 'AmbientWaveSettings' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { WindDistribution: { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 }, WaveAmplitude: 0.1, WindSpeed: 15.0, WindAngle: 10.0, MinWavelength: 0.0, LargeWaveReduction: 8.0, FoamHalfLife: 0.5, FoamThreshold: 0.5, FoamMaxValue: 1.0 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IAmbientWaveSettings DetailWaveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileOffset: 'Vec3' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IVec3 TileOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectSetup: 'WaterEffectSetup' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IWaterEffectSetup? EffectSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Packed: 0 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shader: 'SurfaceShaderBaseAsset' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		ISurfaceShaderBaseAsset? Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectorElevation: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 8.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ProjectorElevation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileDimension: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 64.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float TileDimension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationResolution: 'PlatformScalableInt' in Contact, Havana, PVZGW1, PVZGW2, Warsaw, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Default: 64, Xenon: 32, Ps3: 32, Gen4a: 64, Gen4b: 64, Android: 32, iOS: 32, OSX: 32, Linux: 64 } in Contact, PVZGW2, { Low: 32, Medium: 64, High: 64, Ultra: 128 } in DAI, { Default: 64, Xenon: 32, Ps3: 32, Gen4a: 64, Gen4b: 64 } in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		SimulationResolutionUnion SimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailTileDimension: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 64.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float DetailTileDimension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailSimulationResolution: 'QualityScalableInt' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Low: 32, Medium: 64, High: 64, Ultra: 64 } in Contact, Havana, PVZGW1, PVZGW2, Warsaw, { Low: 64, Medium: 128, High: 128, Ultra: 256 } in DAI.<br/>
		/// </remarks>
		IQualityScalableInt DetailSimulationResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamSplatTexture: 'TextureBaseAsset' in Contact, 'TextureAsset' in DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		InteractiveFoamSplatTextureUnion InteractiveFoamSplatTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamHalfLife: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 2.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float InteractiveFoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamTargetScale: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 5.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float InteractiveFoamTargetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamSplatInterval: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.1 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float InteractiveFoamSplatInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWavesGridCount: 'QualityScalableInt' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Low: 12, Medium: 16, High: 16, Ultra: 16 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IQualityScalableInt InteractiveWavesGridCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWavesCellCount: 'QualityScalableInt' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Low: 256, Medium: 256, High: 256, Ultra: 256 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IQualityScalableInt InteractiveWavesCellCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWaveDisturbanceScale: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float InteractiveWaveDisturbanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreWaveAmplitude: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.3 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ShoreWaveAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreWaveFrequency: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.3 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ShoreWaveFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreWindAngle: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ShoreWindAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreWindWavelength: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 4.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ShoreWindWavelength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreWavelength: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 4.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ShoreWavelength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreDepth: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 16.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float ShoreDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Choppiness: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float Choppiness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveAmplitudeScale: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float WaveAmplitudeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipInfo: 'WaterEntityClipInfo' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Enable: false, ClipFaceNorth: false, ClipFaceSouth: false, ClipFaceEast: false, ClipFaceWest: false } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IWaterEntityClipInfo ClipInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveSimulation: 'Boolean' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: true in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool WaveSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailSimulation: 'QualityScalableBool' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Low: false, Medium: true, High: true, Ultra: true } in Contact, Havana, PVZGW1, PVZGW2, Warsaw, { Low: true, Medium: true, High: true, Ultra: true } in DAI.<br/>
		/// </remarks>
		IQualityScalableBool DetailSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWavesEnable: 'QualityScalableBool' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IQualityScalableBool InteractiveWavesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShorelineEnable: 'Boolean' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool ShorelineEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: true in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawBeforeTerrain: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DrawBeforeTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
