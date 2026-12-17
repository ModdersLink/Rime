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

/// <summary>WaterInteractSettings, in Warsaw.</summary>
public interface IWaterInteractSettings : ISystemSettings
{
	/// <summary>In Warsaw.</summary>
	bool DrawEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawGridEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawUpdateEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableDisturbs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableLOD { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableSPUJobs { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableSimulation { get; set; }
	/// <summary>In Warsaw.</summary>
	float InteractInjectNoiseStrength { get; set; }
	/// <summary>In Warsaw.</summary>
	float InteractMaxSlope { get; set; }
	/// <summary>In Warsaw.</summary>
	float InteractUpdateFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxAmbientSimulationResolution { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxGridScale { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxLiveEditingSimulationCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxLiveEditingVisibleWaterSurfaceCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxSimulationCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxVisibleWaterSurfaceCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MinAmbientSimulationResolution { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinGridScale { get; set; }
	/// <summary>In Warsaw.</summary>
	IQualityScalableFloat PcGridResolutionMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderDebugEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderDebugFreezeViewEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderDebugTexturesEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float RenderFixedAimDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderGenerateDisplacementMipmaps { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderGenerateGradientMipmaps { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RenderGridHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RenderGridWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderOcclusionCullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RenderOcclusionCullJobCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RenderOcclusionGridHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RenderOcclusionGridWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	float RenderProjectorFarPlane { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SimulationJobCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UsePS3CellMemoryBuffers { get; set; }
	/// <summary>In Warsaw.</summary>
	int VirtualHeightfieldAtlasSize { get; set; }
	/// <summary>In Warsaw.</summary>
	int VirtualHeightfieldIndirectionSize { get; set; }
	/// <summary>In Warsaw.</summary>
	float VirtualHeightfieldQuantizationRange { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel WaterQualityLevel { get; set; }
}
