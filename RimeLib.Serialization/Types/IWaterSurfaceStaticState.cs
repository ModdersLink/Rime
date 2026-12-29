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
	/// WaterSurfaceStaticState, declared in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IWaterSurfaceStaticState
	{
		/// <summary>
		/// The type of WaterSurfaceStaticState.Shader, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISurfaceShaderInstanceDataStruct: 'SurfaceShaderInstanceDataStruct' from Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// ISurfaceShaderBaseAsset?: 'SurfaceShaderBaseAsset' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union ShaderUnion(ISurfaceShaderInstanceDataStruct, ISurfaceShaderBaseAsset?);

		/// <summary>
		/// The type of WaterSurfaceStaticState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// ushort: 'UInt16' from PVZGW3.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(uint, ushort);

		/// <remarks>
		/// Shader: 'SurfaceShaderInstanceDataStruct' in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus, 'SurfaceShaderBaseAsset' in PVZGW3, Roboto.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Beyond, Excalibur, Kingston, Talladega, { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } in Glacier, { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } in Morrison, { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null, ConditionalParameters: null, SurfaceShaderName: "" } in Walrus.<br/>
		/// </remarks>
		ShaderUnion Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderLowDetail: 'SurfaceShaderInstanceDataStruct' in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Default: { ConditionalParameters: null, Shader: null, TextureParameters: null, VectorParameters: null, SurfaceShaderName: "", BoolParameters: null, VectorArrayParameters: null } in Beyond, Excalibur, Kingston, Talladega, { Shader: null, ConditionalParameters: null, BoolParameters: null, TextureParameters: null, VectorArrayParameters: null, SurfaceShaderName: "", VectorParameters: null } in Glacier, { TextureParameters: null, VectorParameters: null, ConditionalParameters: null, BoolParameters: null, SurfaceShaderName: "", VectorArrayParameters: null, Shader: null } in Morrison, { Shader: null, BoolParameters: null, VectorParameters: null, VectorArrayParameters: null, TextureParameters: null, ConditionalParameters: null, SurfaceShaderName: "" } in Walrus.<br/>
		/// </remarks>
		ISurfaceShaderInstanceDataStruct ShaderLowDetail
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
		/// InteractiveFoamSplatTexture: 'TextureBaseAsset' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITextureBaseAsset? InteractiveFoamSplatTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effects: 'WaterAmbientFoamEffect[]' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IWaterAmbientFoamEffect> Effects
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
		/// LowDetailDistance: 'QualityScalableFloat' in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in Walrus.<br/>
		/// Default: { Low: 8.0, Medium: 16.0, High: 32.0, Ultra: 64.0 } in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, { Low: 8.0, Medium: 16.0, High: 32.0, Ultra: 64.0, Cinematic: 64.0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat LowDetailDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Beyond, Excalibur, Glacier, Kingston, Morrison, Roboto, Talladega, Walrus, 'UInt16' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectorElevation: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 8.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float ProjectorElevation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveWaveDisturbanceScale: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float InteractiveWaveDisturbanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamHalfLife: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 2.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float InteractiveFoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamSplatInterval: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.1 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float InteractiveFoamSplatInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractiveFoamTargetScale: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 5.0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float InteractiveFoamTargetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipInfo: 'WaterEntityClipInfo' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { ClipFaceWest: false, ClipFaceEast: false, Enable: false, ClipFaceNorth: false, ClipFaceSouth: false } in Beyond, Excalibur, Kingston, Talladega, { ClipFaceEast: false, Enable: false, ClipFaceWest: false, ClipFaceNorth: false, ClipFaceSouth: false } in Glacier, { ClipFaceEast: false, ClipFaceNorth: false, ClipFaceWest: false, ClipFaceSouth: false, Enable: false } in Morrison, { Enable: false, ClipFaceNorth: false, ClipFaceSouth: false, ClipFaceEast: false, ClipFaceWest: false } in PVZGW3, Walrus, { ClipFaceSouth: false, ClipFaceWest: false, ClipFaceNorth: false, ClipFaceEast: false, Enable: false } in Roboto.<br/>
		/// </remarks>
		IWaterEntityClipInfo ClipInfo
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
		/// InteractiveWavesEnable: 'QualityScalableBool' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: true, Medium: true, High: true, Ultra: true } in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, { Low: true, Medium: true, High: true, Ultra: true, Cinematic: true } in Walrus.<br/>
		/// </remarks>
		IQualityScalableBool InteractiveWavesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainVirtualTextureAccessEnable: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool TerrainVirtualTextureAccessEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetailSimulation: 'WaterSimulationHandle' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IWaterSimulationHandle DetailSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoarseSimulation: 'WaterSimulationHandle' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IWaterSimulationHandle CoarseSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSpace: 'TransformSpaceHandle' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ITransformSpaceHandle TransformSpace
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
		/// Simulations: 'WaterSimulationHandle[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IWaterSimulationHandle> Simulations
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
		/// FieldFlagChanged1: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte FieldFlagChanged1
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
	}
}
