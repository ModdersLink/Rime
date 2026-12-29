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
	/// WaterSurfaceEntityData, declared in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWaterSurfaceEntityData :
		IWaterEntityData,
		IGamePhysicsEntityData
	{
		/// <summary>
		/// The type of WaterSurfaceEntityData.ShaderLowDetail, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISurfaceShaderInstanceDataStruct: 'SurfaceShaderInstanceDataStruct' from Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// ISurfaceShaderBaseAsset?: 'SurfaceShaderBaseAsset' from Tunguska, Whiteshark.<br/>
		/// </remarks>
		public union ShaderLowDetailUnion(ISurfaceShaderInstanceDataStruct, ISurfaceShaderBaseAsset?);

		/// <summary>
		/// The type of WaterSurfaceEntityData.Shader, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISurfaceShaderInstanceDataStruct: 'SurfaceShaderInstanceDataStruct' from Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// ISurfaceShaderBaseAsset?: 'SurfaceShaderBaseAsset' from PVZGW3, Roboto, Tunguska, Whiteshark.<br/>
		/// </remarks>
		public union ShaderUnion(ISurfaceShaderInstanceDataStruct, ISurfaceShaderBaseAsset?);

		/// <summary>
		/// The type of WaterSurfaceEntityData.InteractiveFoamSplatTexture, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITextureBaseAsset?: 'TextureBaseAsset' from Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// ITextureAsset?: 'TextureAsset' from Whiteshark.<br/>
		/// </remarks>
		public union InteractiveFoamSplatTextureUnion(ITextureBaseAsset?, ITextureAsset?);

		/// <remarks>
		/// ShoreBlend: 'Vec4' in Beyond, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 0.0 } in Beyond, Excalibur, Morrison, { X: 0.0, Y: 0.0, Z: 1.0, w: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 ShoreBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileOffset: 'Vec3' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 TileOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueryBoxHalfExtent: 'Vec3' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond, Excalibur, Morrison, PVZGW3, Roboto, Talladega, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 QueryBoxHalfExtent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderLowDetail: 'SurfaceShaderInstanceDataStruct' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus, 'SurfaceShaderBaseAsset' in Tunguska, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Casablanca, { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Excalibur, Kingston, Talladega, { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } in Glacier, { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } in Morrison, { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null, ConditionalParameters: null, SurfaceShaderName: "" } in Walrus.<br/>
		/// </remarks>
		ShaderLowDetailUnion ShaderLowDetail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shader: 'SurfaceShaderInstanceDataStruct' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus, 'SurfaceShaderBaseAsset' in PVZGW3, Roboto, Tunguska, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null } in Casablanca, { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Excalibur, Kingston, Talladega, { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } in Glacier, { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } in Morrison, { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null, ConditionalParameters: null, SurfaceShaderName: "" } in Walrus.<br/>
		/// </remarks>
		ShaderUnion Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamSplatTexture: 'TextureBaseAsset' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'TextureAsset' in Whiteshark.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		InteractiveFoamSplatTextureUnion InteractiveFoamSplatTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingAabbs: 'AxisAlignedBox[]' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IAxisAlignedBox> CullingAabbs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectSetup: 'WaterEffectSetup' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		IWaterEffectSetup? EffectSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityMap: 'WaterVisibilityMap[]' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IList<IWaterVisibilityMap> VisibilityMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowDetailDistance: 'QualityScalableFloat' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, Walrus.<br/>
		/// Default: { Low: 8.0, Medium: 16.0, High: 32.0, Ultra: 64.0 } in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Whiteshark, { Low: 8.0, Medium: 16.0, High: 32.0, Ultra: 64.0, Cinematic: 64.0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat LowDetailDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Walrus, Whiteshark, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Packed: 0 } in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWaveDisturbanceScale: 'Float32' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float InteractiveWaveDisturbanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisturbanceDetectionPadding: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto, Talladega, Blittable in Glacier.<br/>
		/// Default: 25.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float DisturbanceDetectionPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamSplatInterval: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float InteractiveFoamSplatInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalWaterDepth: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		float AdditionalWaterDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveAmplitudeScale: 'Float32' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float WaveAmplitudeScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamHalfLife: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float InteractiveFoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreDepth: 'Float32' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 16.0 in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ShoreDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectorElevation: 'Float32' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 8.0 in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ProjectorElevation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamTargetScale: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		float InteractiveFoamTargetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipInfo: 'WaterEntityClipInfo' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Enable: false, ClipFaceNorth: false, ClipFaceSouth: false, ClipFaceEast: false, ClipFaceWest: false } in Casablanca, PVZGW3, Tunguska, Walrus, Whiteshark, { ClipFaceWest: false, ClipFaceEast: false, Enable: false, ClipFaceNorth: false, ClipFaceSouth: false } in Excalibur, Kingston, Talladega, { ClipFaceEast: false, Enable: false, ClipFaceWest: false, ClipFaceNorth: false, ClipFaceSouth: false } in Glacier, { ClipFaceEast: false, ClipFaceNorth: false, ClipFaceWest: false, ClipFaceSouth: false, Enable: false } in Morrison, { ClipFaceSouth: false, ClipFaceWest: false, ClipFaceNorth: false, ClipFaceEast: false, Enable: false } in Roboto.<br/>
		/// </remarks>
		IWaterEntityClipInfo ClipInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWavesEnable: 'QualityScalableBool' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Tunguska, Whiteshark, Blittable | Homogeneous in Casablanca, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Whiteshark, { Low: true, Medium: true, High: true, Ultra: true, Cinematic: true } in Casablanca, Walrus.<br/>
		/// </remarks>
		IQualityScalableBool InteractiveWavesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamEnable: 'QualityScalableBool' in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, { Low: false, Medium: false, High: false, Ultra: false, Cinematic: false } in Walrus.<br/>
		/// </remarks>
		IQualityScalableBool InteractiveFoamEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateSurfaceBoxShape: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Kingston, Morrison, false in Excalibur.<br/>
		/// </remarks>
		bool CreateSurfaceBoxShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainVirtualTextureAccessEnable: 'Boolean' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		bool TerrainVirtualTextureAccessEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoreEnable: 'Boolean' in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// Default: false in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ShoreEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoleDepth: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1.0 in Casablanca.<br/>
		/// </remarks>
		float HoleDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveMinGridSize: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 4 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint InteractiveMinGridSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveMaxGridSize: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 16 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint InteractiveMaxGridSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWaveSpeed: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2.7 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float InteractiveWaveSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWaveDampening: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.7 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float InteractiveWaveDampening
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskTexture: 'TextureBaseAsset' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		ITextureBaseAsset? MaskTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskAmplitudeScaleChannel: 'MaskChannel' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		MaskChannel MaskAmplitudeScaleChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlapScale: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 OverlapScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionShaderInstanceKey: 'UInt64' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ulong ExpressionShaderInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTResolution: 'PlatformScalableInt' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Xb1: 512, Ios: 256, Ps5: 512, Default: 512, Xbsx: 512, Linux: 512, Sprout: 256, Android: 256, Nx: 256, Ps4: 512, Osx: 256 } in Glacier.<br/>
		/// </remarks>
		IPlatformScalableInt InteractiveFFTResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPatchTrianglePixelSize: 'QualityScalableFloat' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Low: 32.0, Medium: 32.0, High: 32.0, Ultra: 32.0 } in Glacier.<br/>
		/// </remarks>
		IQualityScalableFloat TargetPatchTrianglePixelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x51b13362: 'QualityScalableFloat' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Low: 16.0, Medium: 16.0, High: 16.0, Ultra: 16.0 } in Glacier.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x51b13362
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x00443c65: 'QualityScalableFloat' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Glacier.<br/>
		/// </remarks>
		IQualityScalableFloat _field_0x00443c65
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlapShear: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 OverlapShear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf6c7b1b7: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float _field_0xf6c7b1b7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightQueryIterations: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3 in Glacier.<br/>
		/// </remarks>
		uint HeightQueryIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTDisturbanceScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTDisturbanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTFoamHalfLife: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTFoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTSimulationMode: 'WaterInteractiveFFTSimulationMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		WaterInteractiveFFTSimulationMode InteractiveFFTSimulationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb5ae9801: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xb5ae9801
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTFoamScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTFoamScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTFoamBlurScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTFoamBlurScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTChoppiness: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTChoppiness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTWaveHalfLife: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 128.0 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTWaveHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTFoamThreshold: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.02 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTFoamThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc55d7c55: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.5 in Glacier.<br/>
		/// </remarks>
		float _field_0xc55d7c55
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlapRotationDeg: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float OverlapRotationDeg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x99fd6b67: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x99fd6b67
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationRiverFlowPeriod: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2.0 in Glacier.<br/>
		/// </remarks>
		float SimulationRiverFlowPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttenuationType: 'OceanWavesAttenuationType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		OceanWavesAttenuationType AttenuationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsHeightQueryMode: 'WaterOceanPhysicsHeightQueryMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		WaterOceanPhysicsHeightQueryMode PhysicsHeightQueryMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xac8452cf: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.2 in Glacier.<br/>
		/// </remarks>
		float _field_0xac8452cf
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RiverMaxFlow: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 5.0 in Glacier.<br/>
		/// </remarks>
		float RiverMaxFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTFade: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.05 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTFade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x73bdfff8: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x73bdfff8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb5e8e717: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.3 in Glacier.<br/>
		/// </remarks>
		float _field_0xb5e8e717
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x083618a0: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x083618a0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTArea: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 128.0 in Glacier.<br/>
		/// </remarks>
		float InteractiveFFTArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFFTSimulationEnable: 'QualityScalableBool' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Low: false, Medium: false, High: false, Ultra: false } in Glacier.<br/>
		/// </remarks>
		IQualityScalableBool InteractiveFFTSimulationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsingDefaultExpressionShader: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UsingDefaultExpressionShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0dcf66e0: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x0dcf66e0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsingRiverOffset: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UsingRiverOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsingRiverVertexCull: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UsingRiverVertexCull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RiverFlowAffectsSimulation: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RiverFlowAffectsSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe95d1d95: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xe95d1d95
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlapEnable: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool OverlapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2274087d: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool _field_0x2274087d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaskVisibilityChannel: 'MaskVisibilityChannel' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1 in Roboto.<br/>
		/// </remarks>
		MaskVisibilityChannel MaskVisibilityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDisplacementScale: 'Vec3' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec3 MaxDisplacementScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWavesGridCount: 'QualityScalableInt' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Low: 12, Medium: 16, High: 16, Ultra: 16 } in Whiteshark.<br/>
		/// </remarks>
		IQualityScalableInt InteractiveWavesGridCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWavesCellCount: 'QualityScalableInt' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { Low: 256, Medium: 256, High: 256, Ultra: 256 } in Whiteshark.<br/>
		/// </remarks>
		IQualityScalableInt InteractiveWavesCellCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
