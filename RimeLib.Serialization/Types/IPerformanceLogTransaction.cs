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
	/// PerformanceLogTransaction, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IPerformanceLogTransaction :
		IDevTelemetryTransaction
	{
		/// <remarks>
		/// CpuAverage: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float CpuAverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuAverage: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float GpuAverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeCpuMemory: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float FreeCpuMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeGpuMemory: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float FreeGpuMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllocGpuMemory: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float AllocGpuMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllocCpuMemory: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float AllocCpuMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawCallCount: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint DrawCallCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimitiveCount: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint PrimitiveCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Received: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint Received
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sent: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint Sent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReceivedAverage: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float ReceivedAverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SentAverage: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float SentAverage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelInfo: 'PerformanceLevelInfo' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { View: { x: 0.0, y: 0.0, z: 0.0 }, Position: { x: 0.0, y: 0.0, z: 0.0 }, GameMode: "", GameTime: 0.0, LevelName: "" } in NFS12.<br/>
		/// </remarks>
		IPerformanceLevelInfo LevelInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FpsHistogram: 'NFSPerformanceFpsHistogram' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Below5: 0.0, Below10: 0.0, Below15: 0.0, Below20: 0.0, Below25: 0.0, Below29: 0.0, Below30: 0.0, Above30: 0.0 } in NFS12.<br/>
		/// </remarks>
		INFSPerformanceFpsHistogram FpsHistogram
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Details: 'NFSPerformanceCpuGpuDetails' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { CpuServer: { Average: 0.0, Max: 0.0 }, CpuClient: { Average: 0.0, Max: 0.0 }, CpuClientUpdateGame: { Average: 0.0, Max: 0.0 }, CpuClientSim: { Average: 0.0, Max: 0.0 }, CpuClientAI: { Average: 0.0, Max: 0.0 }, CpuClientAINav: { Average: 0.0, Max: 0.0 }, CpuClientRenderBuild: { Average: 0.0, Max: 0.0 }, CpuClientRenderDraw: { Average: 0.0, Max: 0.0 }, CpuClientRenderDispatch: { Average: 0.0, Max: 0.0 }, CpuClientLightingJob: { Average: 0.0, Max: 0.0 }, CpuClientEmitterJob: { Average: 0.0, Max: 0.0 }, CpuClientMLAAJob: { Average: 0.0, Max: 0.0 }, GpuTotal: { Average: 0.0, Max: 0.0 }, GpuWorld: { Average: 0.0, Max: 0.0 }, GpuCars: { Average: 0.0, Max: 0.0 }, GpuLighting: { Average: 0.0, Max: 0.0 }, GpuEffects: { Average: 0.0, Max: 0.0 }, GpuParticles: { Average: 0.0, Max: 0.0 }, GpuPost: { Average: 0.0, Max: 0.0 }, GpuUI: { Average: 0.0, Max: 0.0 }, GpuWorldsAndCars: { Average: 0.0, Max: 0.0 } } in NFS12.<br/>
		/// </remarks>
		INFSPerformanceCpuGpuDetails Details
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AverageFps: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float AverageFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFps: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float MinFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFps: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float MaxFps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
