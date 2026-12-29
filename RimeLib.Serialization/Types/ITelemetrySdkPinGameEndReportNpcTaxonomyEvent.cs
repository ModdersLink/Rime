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
	/// TelemetrySdkPinGameEndReportNpcTaxonomyEvent, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinGameEndReportNpcTaxonomyEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// end_reason: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string end_reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// game_attr: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString game_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// game_stats: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString game_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gdur: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint gdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// player_list: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString player_list
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// score_stats: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString score_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// sdur: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint sdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// teams_stats: 'RawJsonString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { RawJson: "" } in Incom.<br/>
		/// </remarks>
		IRawJsonString teams_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
