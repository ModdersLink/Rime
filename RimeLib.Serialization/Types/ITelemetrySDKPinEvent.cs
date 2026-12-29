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
	/// TelemetrySDKPinEvent, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySDKPinEvent :
		ITelemetryLogEvent
	{
		/// <remarks>
		/// eventHeaderModifier: 'TelemetrySDKPinEventHeaderModifier' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		ITelemetrySDKPinEventHeaderModifier eventHeaderModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PinEventName: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string PinEventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackChanges: 'Boolean' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, FC25, Incom, Madden25, Morrison, PVZGW3, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		bool TrackChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerPlatformOverride: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// </remarks>
		string ServerPlatformOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerTitleIdOverride: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// </remarks>
		string ServerTitleIdOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerTitleIdTypeOverride: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// </remarks>
		string ServerTitleIdTypeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
