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

/// <summary>MeshSettings, in Venice, Warsaw.</summary>
public interface IMeshSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	QualityLevel CastDynamicEnvmapQualityLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel CastPlanarReflectionQualityLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel CastSunShadowQualityLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ForceLod { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float GlobalLodScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool LoadingEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel MeshQualityLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string OverrideShadersMeshName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string OverrideShadersShaderName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ShadowDistanceScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TessellationBackFaceCullingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TessellationEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float TessellationForceTessellationFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	float TessellationMaxDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float TessellationMaxDistanceFade { get; set; }
	/// <summary>In Warsaw.</summary>
	float TessellationMaxFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TessellationScreenSpaceAdativeEnable { get; set; }
}
