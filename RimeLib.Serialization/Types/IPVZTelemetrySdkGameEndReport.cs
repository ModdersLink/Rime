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
	/// PVZTelemetrySdkGameEndReport, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZTelemetrySdkGameEndReport :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// end_reason: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string end_reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// player_list: 'RawJsonString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { RawJson: "" } in PVZGW3.<br/>
		/// </remarks>
		IRawJsonString player_list
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// gdur: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint gdur
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// status_code: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string status_code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// game_stats: 'RawJsonString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { RawJson: "" } in PVZGW3.<br/>
		/// </remarks>
		IRawJsonString game_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// game_attr: 'RawJsonString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { RawJson: "" } in PVZGW3.<br/>
		/// </remarks>
		IRawJsonString game_attr
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// teams_stats: 'RawJsonString' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { RawJson: "" } in PVZGW3.<br/>
		/// </remarks>
		IRawJsonString teams_stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
