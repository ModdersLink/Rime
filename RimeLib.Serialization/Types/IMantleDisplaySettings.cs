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
	/// MantleDisplaySettings, declared in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMantleDisplaySettings :
		IBaseDisplaySettings,
		IDataContainer
	{
		/// <remarks>
		/// MaxValidationLevel: 'UInt32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MaxValidationLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidationLevel: 'UInt32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ValidationLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimestampCalibrationFrequency: 'Float32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: -1.0 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float TimestampCalibrationFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuIndex: 'Int32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: -1 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int GpuIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiGpuMaxCount: 'UInt32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 4 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MultiGpuMaxCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossDisplayPresent: 'Int32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: -1 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int CrossDisplayPresent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulateMultiGpuCount: 'UInt32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint SimulateMultiGpuCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramePacingMethod: 'UInt32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 2 in Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Warsaw, Whiteshark, 1 in PVZGW1.<br/>
		/// </remarks>
		uint FramePacingMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramePacingDampeningFactor: 'Float32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 0.85 in Contact, DAI, Genesis, Havana, PVZGW2, Pamplona, Warsaw, Whiteshark, 0.95 in PVZGW1.<br/>
		/// </remarks>
		float FramePacingDampeningFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramePacingSpikeFilterThreshold: 'Float32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FramePacingSpikeFilterThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramePacingHistorySize: 'UInt32' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: 32 in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint FramePacingHistorySize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFrameDescriptorSetSlotCount: 'UInt32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 262144 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		uint MaxFrameDescriptorSetSlotCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppName: 'CString' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: "Battlefield" in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		string AppName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppVersion: 'UInt32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 4 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		uint AppVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmdMinCatalystVersion: 'CString' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: "13.12" in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		string AmdMinCatalystVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmdMinDriverPackagingVersion: 'CString' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: "13.251" in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		string AmdMinDriverPackagingVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreakOnError: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool BreakOnError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BreakOnWarning: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool BreakOnWarning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemoryPoolingEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool MemoryPoolingEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuProfilerEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool GpuProfilerEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimestampCalibrationEnable: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: true in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool TimestampCalibrationEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiGpuEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool MultiGpuEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommandBuffersEnable: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: true in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool CommandBuffersEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComputeQueueEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ComputeQueueEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DmaQueueEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, Genesis, PVZGW2, Pamplona, Whiteshark, true in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool DmaQueueEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimerQueueEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool TimerQueueEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedMsaaEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AdvancedMsaaEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FmaskEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool FmaskEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionQueryCopyEnable: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: true in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool OcclusionQueryCopyEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimestampQueriesEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool TimestampQueriesEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DepthBoundsEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool DepthBoundsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuadListEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool QuadListEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RectListEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RectListEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CmdBufferOptimizePipelineSwitch: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CmdBufferOptimizePipelineSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CmdBufferOptimizeDescriptorSetSwitch: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CmdBufferOptimizeDescriptorSetSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CmdBufferOptimizeGpuSmallBatch: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CmdBufferOptimizeGpuSmallBatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CmdBufferOptimizeOneTimeEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool CmdBufferOptimizeOneTimeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderAccessOptimalEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RenderAccessOptimalEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseReservedJobThreads: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseReservedJobThreads
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDriverPreferredMemoryLocations: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ForceDriverPreferredMemoryLocations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VideoSharedAsSystemSharedOnIntegrated: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool VideoSharedAsSystemSharedOnIntegrated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubmitJobEnable: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: true in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool SubmitJobEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawStats: 'Boolean' in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new bool DrawStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncResourceManagerEnable: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: false in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool AsyncResourceManagerEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDriverRequired: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: true in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool MinDriverRequired
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullscreenHeight: 'UInt32' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new uint FullscreenHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullscreenWidth: 'UInt32' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new uint FullscreenWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullscreenRefreshRate: 'Float32' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0.0 in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new float FullscreenRefreshRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullscreenOutputIndex: 'Int32' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Warsaw, 0 in PVZGW1.<br/>
		/// </remarks>
		new int FullscreenOutputIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresentInterval: 'Int32' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: 1 in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new int PresentInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderAheadLimit: 'Int32' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new int RenderAheadLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fullscreen: 'Boolean' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new bool Fullscreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowBordersEnable: 'Boolean' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: true in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new bool WindowBordersEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VSyncEnable: 'Boolean' in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in DAI, Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		new bool VSyncEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowPositionX: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		int WindowPositionX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowPositionY: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		int WindowPositionY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowedHeight: 'UInt32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		new uint WindowedHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowedWidth: 'UInt32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0 in PVZGW1.<br/>
		/// </remarks>
		new uint WindowedWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
