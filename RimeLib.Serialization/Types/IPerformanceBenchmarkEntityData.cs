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
	/// PerformanceBenchmarkEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPerformanceBenchmarkEntityData :
		IEntityData
	{
		/// <remarks>
		/// FrameTimeSimConfig: 'PerformanceBenchmarkStatConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ScoreProvider: null } in Morrison.<br/>
		/// </remarks>
		IPerformanceBenchmarkStatConfig FrameTimeSimConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameTimeConfig: 'PerformanceBenchmarkStatConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ScoreProvider: null } in Morrison.<br/>
		/// </remarks>
		IPerformanceBenchmarkStatConfig FrameTimeConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObservedTimingEvents: 'PerformanceBenchmarkObservedTimingEvent[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPerformanceBenchmarkObservedTimingEvent> ObservedTimingEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BenchmarkId: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string BenchmarkId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemUsedCpuConfig: 'PerformanceBenchmarkStatConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ScoreProvider: null } in Morrison.<br/>
		/// </remarks>
		IPerformanceBenchmarkStatConfig MemUsedCpuConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrameTimeGpuConfig: 'PerformanceBenchmarkStatConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ScoreProvider: null } in Morrison.<br/>
		/// </remarks>
		IPerformanceBenchmarkStatConfig FrameTimeGpuConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreTransformationDelegate: 'PerformanceBenchmarkScoreTransformationDelegate' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		PerformanceBenchmarkScoreTransformationDelegate ScoreTransformationDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BenchmarkVersion: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int BenchmarkVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportInterval: 'UInt16' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ushort ReportInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnReport: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ResetOnReport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportOnStop: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ReportOnStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportToTelmetry: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ReportToTelmetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnStart: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ResetOnStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnReportToTelemetry: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ResetOnReportToTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
