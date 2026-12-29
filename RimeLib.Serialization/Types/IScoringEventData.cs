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
	/// ScoringEventData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IScoringEventData :
		IAbstractScoringEventData
	{
		/// <remarks>
		/// ParamX: 'StatsCategoryBaseData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatsCategoryBaseData? ParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeasuringStat: 'StatEventData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatEventData? MeasuringStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamY: 'StatsCategoryBaseData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IStatsCategoryBaseData? ParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketScores: 'BucketScoreData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IBucketScoreData> BucketScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryEvent: 'TelemetryEventData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ITelemetryEventData? TelemetryEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Limit: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float Limit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionSid: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string DescriptionSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
