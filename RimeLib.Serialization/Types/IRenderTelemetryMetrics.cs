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
	/// RenderTelemetryMetrics, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IRenderTelemetryMetrics
	{
		/// <remarks>
		/// AngleDegrees: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint AngleDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuTiming: 'GPUBudgetTimings' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Total: 0.0, World: 0.0, Lighting: 0.0, Particles: 0.0, Effects: 0.0, Post: 0.0, TerrainVtex: 0.0 } in NFS12.<br/>
		/// </remarks>
		IGPUBudgetTimings GpuTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JobTiming: 'JobTimings' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { RenderDispatch: 0.0, RenderBuild: 0.0, RenderDraw: 0.0, EmitterBuildDraw: 0.0, Lighting: 0.0, Mlaa: 0.0 } in NFS12.<br/>
		/// </remarks>
		IJobTimings JobTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderDispatch: 'RenderDispatchMetrics' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { DrawBlockCount: 0, DrawCallCount: 0, InstanceCount: 0, PrimitiveCount: 0, ShaderFrameMemory: 0, FrameLocalMemory: 0, FrameMainMemory: 0 } in NFS12.<br/>
		/// </remarks>
		IRenderDispatchMetrics RenderDispatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FramerateTiming: 'FramerateMetrics' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { AvgFps: 0.0, MinFps: 0.0 } in NFS12.<br/>
		/// </remarks>
		IFramerateMetrics FramerateTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
