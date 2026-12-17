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

/// <summary>MantleDisplaySettings, in Warsaw.</summary>
public interface IMantleDisplaySettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool AdvancedMsaaEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BreakOnError { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BreakOnWarning { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CmdBufferOptimizeDescriptorSetSwitch { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CmdBufferOptimizeGpuSmallBatch { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CmdBufferOptimizeOneTimeEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool CmdBufferOptimizePipelineSwitch { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ComputeQueueEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int CrossDisplayPresent { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DepthBoundsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DmaQueueEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawStats { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FmaskEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceDriverPreferredMemoryLocations { get; set; }
	/// <summary>In Warsaw.</summary>
	float FramePacingDampeningFactor { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FramePacingHistorySize { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FramePacingMethod { get; set; }
	/// <summary>In Warsaw.</summary>
	float FramePacingSpikeFilterThreshold { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Fullscreen { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FullscreenHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	int FullscreenOutputIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	float FullscreenRefreshRate { get; set; }
	/// <summary>In Warsaw.</summary>
	uint FullscreenWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	int GpuIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	bool GpuProfilerEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MaxValidationLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MemoryPoolingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MultiGpuEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MultiGpuMaxCount { get; set; }
	/// <summary>In Warsaw.</summary>
	int PresentInterval { get; set; }
	/// <summary>In Warsaw.</summary>
	bool QuadListEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RectListEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RenderAccessOptimalEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int RenderAheadLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SimulateMultiGpuCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SubmitJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TimerQueueEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TimestampQueriesEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseReservedJobThreads { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VSyncEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ValidationLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VideoSharedAsSystemSharedOnIntegrated { get; set; }
	/// <summary>In Warsaw.</summary>
	bool WindowBordersEnable { get; set; }
}
