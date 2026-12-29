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
	/// TerrainLayerGraphData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ITerrainLayerGraphData :
		IAsset
	{
		/// <remarks>
		/// OutputExpressionShader: 'ComputeVTData' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { Output: { TextureSetId: 0, Writes: 0, Reads: 0, OpaqueReads: 0, TransparentWrites: 0, CullingMode: 0 }, ShaderKeys: null, Layers: null, SurfaceShaderWithHolesRootName: "", SurfaceShaderRootName: "", SourceShaderRootName: "", ShaderLayerMasks: null, LayerCount: 0, LayerResultCount: 0, DynamicMaskEnable: false } in Beyond, Excalibur, { Output: { TextureSetId: 0, Writes: 0, Reads: 0, OpaqueReads: 0, TransparentWrites: 0, CullingMode: 0 }, ShaderKeys: null, Layers: null, SurfaceShaderWithHolesRootName: "", SurfaceShaderRootName: "", ShaderLayerMasks: null, LayerCount: 0, LayerResultCount: 0, DynamicMaskEnable: false, _field_0x66e14502: false } in Kingston, { Output: { Writes: 0, TextureSetId: 0, OpaqueReads: 0, TransparentWrites: 0, Reads: 0, CullingMode: 0 }, ShaderKeys: null, SurfaceShaderWithHolesRootName: "", SurfaceShaderRootName: "", Layers: null, SourceShaderRootName: "", ShaderLayerMasks: null, LayerResultCount: 0, LayerCount: 0, DynamicMaskEnable: false } in Morrison.<br/>
		/// </remarks>
		IComputeVTData OutputExpressionShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayerGraphs: 'LayerGraphData' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ILayerGraphData? LayerGraphs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLayerGraphsResource: 'ResourceRef' in FC25, Madden25.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25.<br/>
		/// </remarks>
		ResourceRef TerrainLayerGraphsResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
