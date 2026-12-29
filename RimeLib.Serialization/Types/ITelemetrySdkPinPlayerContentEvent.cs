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
	/// TelemetrySdkPinPlayerContentEvent, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
	/// </remarks>
	public interface ITelemetrySdkPinPlayerContentEvent :
		ITelemetrySDKPinEvent
	{
		/// <remarks>
		/// content: 'RawJsonString' in Beyond, Casablanca, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: none in Beyond, Casablanca, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Default: { RawJson: "" } in Beyond, Casablanca, Morrison, PVZGW3.<br/>
		/// </remarks>
		IRawJsonString content
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Glacier, Morrison, PVZGW3.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Content: 'RawJsonString' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { RawJson: "" } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IRawJsonString Content
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
