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
	/// PlanarGrassEntityData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPlanarGrassEntityData :
		IGrassEntityData
	{
		/// <remarks>
		/// TranslucencyColorModulator: 'Vec3' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec3 TranslucencyColorModulator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutFieldBakedLightMapsProcessingData: 'FieldBakedLightMapsProcessingData' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { BakedVisibilityProcessingShaderName: "", PitchMaterialName: "", EnlightenProcessingShaderName: "", Valid: false } in FC25, Madden25, { BakedVisibilityProcessingInstanceKey: 0, EnlightenProcessingInstanceKey: 0, EnlightenProcessingShaderName: "", PitchMaterialName: "", BakedVisibilityProcessingShaderName: "", Valid: false } in FC26, { EnlightenProcessingInstanceKey: 0, PitchMaterialName: "", EnlightenProcessingShaderName: "", Valid: false } in Madden26.<br/>
		/// </remarks>
		IFieldBakedLightMapsProcessingData OutFieldBakedLightMapsProcessingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutInfiniteGrassProcessingData: 'InfiniteGrassProcessingData' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { ProcessingShaderName: "", PitchMaterialName: "", Valid: false } in FC25, Madden25, { ProcessingInstanceKey: 0, PitchMaterialName: "", ProcessingShaderName: "", Valid: false } in FC26, Madden26.<br/>
		/// </remarks>
		IInfiniteGrassProcessingData OutInfiniteGrassProcessingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutProcessingPasses: 'PlanarGrassProcessingData[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPlanarGrassProcessingData> OutProcessingPasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalTexture: 'TextureBaseAsset' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ITextureBaseAsset? DecalTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteGrassMaterialInfo: 'InfiniteGrassMaterialInfo' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IInfiniteGrassMaterialInfo? InfiniteGrassMaterialInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceMaterialList: 'PlanarGrassMaterialList' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IPlanarGrassMaterialList? SourceMaterialList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldBakedLightMapsMaterialInfo: 'FieldBakedLightMapsMaterialInfo' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IFieldBakedLightMapsMaterialInfo? FieldBakedLightMapsMaterialInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchMesh: 'MeshBaseAsset[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IMeshBaseAsset?> PitchMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarShadowParallaxScale: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float PlanarShadowParallaxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrassSurfaceMask: 'UInt32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC25, FC26.<br/>
		/// </remarks>
		uint GrassSurfaceMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldColorRuntimeTextureHandle: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		int FieldColorRuntimeTextureHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldInteractionInstanceID: 'UInt32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		uint FieldInteractionInstanceID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslucencyIndirectInfluence: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.5 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float TranslucencyIndirectInfluence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TranslucencyStrength: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float TranslucencyStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseVisualEnvironmentShaderParams: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool UseVisualEnvironmentShaderParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawEnable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool DrawEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawInfiniteGrassEnable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool DrawInfiniteGrassEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridColorMapOverlayEnable: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool GridColorMapOverlayEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldDivotMaskTextureParameterKey: 'ParamDbKeySerialized' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in FC26, Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized FieldDivotMaskTextureParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecalTextureParameterKey: 'ParamDbKeySerialized' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in FC26.<br/>
		/// </remarks>
		IParamDbKeySerialized DecalTextureParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldColorTextureParameterKey: 'ParamDbKeySerialized' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in FC26, Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized FieldColorTextureParameterKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseClipmapProbesLighting: 'Boolean' in FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool UseClipmapProbesLighting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
