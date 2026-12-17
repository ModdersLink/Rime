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

/// <summary>DxDisplaySettings, in Venice, Warsaw.</summary>
public interface IDxDisplaySettings : ISystemSettings
{
	/// <summary>In Venice, Warsaw.</summary>
	string AmdMinDriverVersion { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AmdQuadsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AnnotationInterfaceEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AsyncCmdListExecutionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CreateMinimalWindow { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<int> DebugBreakIgnoredIDs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugBreakOnErrorEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugBreakOnInfoEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugBreakOnWarningEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DebugInfoEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DebugInfoOutputEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DepthBoundsExtensionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DiscardFrameTempBuffersEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DriverInternalThreadingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Dx10Dot0Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Dx10Dot1Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Dx10PlusEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Dx11Dot1Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Dx11Dot1RuntimeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Dx11Enable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DxDiagDriverDetectionEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EndFrameJobEnable { get; set; }
	/// <summary>In Venice.</summary>
	int ForceRenderAheadLimit { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceRenderTargetInEsramTest { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Fullscreen { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint FullscreenHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FullscreenModeEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int FullscreenOutputIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FullscreenRefreshRate { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint FullscreenWidth { get; set; }
	/// <summary>In Warsaw.</summary>
	bool LowResDisplayPlaneEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float LowResDisplayPlaneScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MinDriverRequired { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MultiGpuValidationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool NullDriverEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool NvApiEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool NvPerfHudEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint NvidiaMinDriverVersion { get; set; }
	/// <summary>In Warsaw.</summary>
	bool PixProfilingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PresentImmediateThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int PresentInterval { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RefDriverEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	int RenderAheadLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoConvergenceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoDepth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool StereoEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoSeparationScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StereoSoldierZoomConvergenceScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool StereoSplitScreenEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TripleBufferingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool VSyncEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VideoOutSrgbFullEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VideoOutSrgbToRec709Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool WarpDriverEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool WindowBordersEnable { get; set; }
}
