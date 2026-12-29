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
	/// TelemetrySettings, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Tunguska, Walrus.<br/>
	/// Default of SystemSettings.Name: "Telemetry" in Contact, Genesis, PVZGW2, Tunguska.<br/>
	/// </remarks>
	public interface ITelemetrySettings :
		ISystemSettings
	{
		/// <remarks>
		/// StreamFormats: 'TelemetryStreamFormat[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ITelemetryStreamFormat?> StreamFormats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FileLocation: 'CString' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, FC25, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "/temp/" in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Glacier, Incom, Madden25, Morrison, PVZGW2, PVZGW3, Walrus.<br/>
		/// </remarks>
		string FileLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transports: 'TelemetryTransportData[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<ITelemetryTransportData?> Transports
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Streams: 'StreamData[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IStreamData?> Streams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Telemetry3BufferSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint Telemetry3BufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LogLevel: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Morrison, PVZGW3.<br/>
		/// </remarks>
		int LogLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableServerLintValidation: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, FC25, Madden25, Morrison, Blittable | Homogeneous in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		bool EnableServerLintValidation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VersionName: 'CString' in Genesis, Tunguska.<br/>
		/// Flags: LayoutImmutable in Genesis, Tunguska.<br/>
		/// Default: "1.0" in Genesis, Tunguska.<br/>
		/// </remarks>
		string VersionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectIdMap: 'PlatformToProjectId[]' in Genesis, Tunguska.<br/>
		/// Flags: none in Genesis, Tunguska.<br/>
		/// </remarks>
		IList<IPlatformToProjectId> ProjectIdMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsProduction: 'Boolean' in Genesis, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Tunguska.<br/>
		/// Default: false in Genesis, Tunguska.<br/>
		/// </remarks>
		bool IsProduction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
