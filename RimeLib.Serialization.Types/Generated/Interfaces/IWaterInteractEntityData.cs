///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>WaterInteractEntityData, in Havana, Warsaw.</summary>
public interface IWaterInteractEntityData : IGamePhysicsEntityData, IGameComponentEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAmbientWaveSettings AmbientWaveSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Choppiness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ClientRuntimeTransformationCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IWaterEntityClipInfo ClipInfo { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableBool DetailSimulation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableInt DetailSimulationResolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DetailTileDimension { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAmbientWaveSettings DetailWaveSettings { get; set; }
	/// <summary>In Havana.</summary>
	bool DrawBeforeTerrain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IWaterEffectSetup> EffectSetup { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InteractiveFoamHalfLife { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InteractiveFoamSplatInterval { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> InteractiveFoamSplatTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InteractiveFoamTargetScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InteractiveWaveDisturbanceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableInt InteractiveWavesCellCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableBool InteractiveWavesEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableInt InteractiveWavesGridCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IMaterialDecl MaterialPair { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProjectorElevation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ServerRuntimeTransformationCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISurfaceShaderBaseAsset> Shader { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShoreDepth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShoreWaveAmplitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShoreWaveFrequency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShoreWavelength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShoreWindAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShoreWindWavelength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShorelineEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPlatformScalableInt SimulationResolution { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TileDimension { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 TileOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Visible { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WaveAmplitudeScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool WaveSimulation { get; set; }
}
