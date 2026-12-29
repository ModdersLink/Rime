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
	/// RenderPerformanceTransaction, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IRenderPerformanceTransaction :
		IDevTelemetryTransaction
	{
		/// <remarks>
		/// Position: 'Vec3' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in NFS12.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// list: 'RenderTelemetryMetrics[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IRenderTelemetryMetrics> list
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncMemoryStats: 'AsyncMemoryStatsTelemetry' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { MemoryTypeGrandTotals: null, Categories: null } in NFS12.<br/>
		/// </remarks>
		IAsyncMemoryStatsTelemetry AsyncMemoryStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeCellMemory: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0.0 in NFS12.<br/>
		/// </remarks>
		float FreeCellMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
