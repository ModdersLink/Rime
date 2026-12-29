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
	/// GrassSurfaceData, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassSurfaceData :
		IDataContainer
	{
		/// <remarks>
		/// RenderingSlicesXZRMShaderName: 'CString' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string RenderingSlicesXZRMShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridMapProcessingShaders: 'GrassSurfaceGridMapData[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IGrassSurfaceGridMapData> GridMapProcessingShaders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfacePerformanceTemplate: 'GrassSurfacePerformanceAsset' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IGrassSurfacePerformanceAsset? SurfacePerformanceTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingSlicesXZShaderName: 'CString' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string RenderingSlicesXZShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingSlicesYShaderName: 'CString' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string RenderingSlicesYShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceAppearanceTemplate: 'GrassSurfaceAppearanceAsset' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IGrassSurfaceAppearanceAsset? SurfaceAppearanceTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainLayerIndexes: 'UInt32[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<uint> TerrainLayerIndexes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingGeometryShaderName: 'CString' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string RenderingGeometryShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalOffset: 'Float32' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		float VerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccurateHeightMapEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool AccurateHeightMapEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapProcessingTerrainShaderParametersEnable: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool MapProcessingTerrainShaderParametersEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawEnabled: 'Boolean' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in Beyond, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool DrawEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfacePerformanceTemplateQualityOverrides: 'GrassSurfacePerformanceQualityOverrides' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { Ultra: null, Low: null, Medium: null, High: null } in FC26.<br/>
		/// </remarks>
		IGrassSurfacePerformanceQualityOverrides SurfacePerformanceTemplateQualityOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingSlicesXZExpressionInstanceKey: 'UInt64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		ulong RenderingSlicesXZExpressionInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingGeometryExpressionInstanceKey: 'UInt64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		ulong RenderingGeometryExpressionInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingSlicesXZRMExpressionInstanceKey: 'UInt64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		ulong RenderingSlicesXZRMExpressionInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderingSlicesYExpressionInstanceKey: 'UInt64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		ulong RenderingSlicesYExpressionInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GibsModeOverride: 'GibsModeOverride' in FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 1 in FC26, Madden25.<br/>
		/// </remarks>
		GibsModeOverride GibsModeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSurfaceHeight: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool OverrideSurfaceHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridMapLightingSupportGibsEnable: 'Boolean' in FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: true in FC26, Madden25.<br/>
		/// </remarks>
		bool GridMapLightingSupportGibsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreTerrain: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool IgnoreTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
