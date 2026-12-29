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
	/// TelemetrySdkPinCustomizationEvent, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinCustomizationEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// type: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		string type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// target: 'CString' in Beyond, Casablanca, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		string target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// selection: 'RawJsonString' in Beyond, Casablanca, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		IRawJsonString selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, PVZGW3.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'CString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selection: 'RawJsonString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { RawJson: "" } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IRawJsonString Selection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
