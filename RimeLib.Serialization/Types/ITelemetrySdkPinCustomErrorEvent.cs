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
	/// TelemetrySdkPinCustomErrorEvent, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinCustomErrorEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// severity: 'CString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: "" in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		string severity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metadata: 'RawJsonString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { RawJson: "" } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IRawJsonString metadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// custom_error: 'CString' in Contact, PVZGW2.<br/>
		/// Flags: LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: "" in Contact, PVZGW2.<br/>
		/// </remarks>
		string custom_error
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
