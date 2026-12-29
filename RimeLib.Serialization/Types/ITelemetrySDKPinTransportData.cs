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
	/// TelemetrySDKPinTransportData, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ITelemetrySDKPinTransportData :
		ITelemetryTransportData
	{
		/// <remarks>
		/// EventHeaderConfig: 'TelemetrySDKPinEventHeaderConfig' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { TitleId: "", DateOfBirth: "", ExpInfo: "", PlayerIdType: "", Level: "", ClientIp: "", ExperimentId: "", MacAddress: "", Map: "", GameMode: "", OtherPlayerIds: "", CustomEventHeaders: "", IsMlu: "", Subs: "", IsPlayer: "", GameType: "", DeviceIdMap: "", PlayerId: "", ReleaseType: "", IsSess: "", LevelName: "", TitleIdType: "", Platform: "", ModeType: "" } in Beyond, FC25, FC26, Madden25, Talladega, { OtherPlayerIds: "", DateOfBirth: "", ExperimentId: "", PlayerIdType: "", PlayerId: "", TitleIdType: "", TitleId: "", ReleaseType: "", Platform: "", MacAddress: "", DeviceIdMap: "", GameMode: "", GameType: "", ModeType: "", Map: "", Level: "", LevelName: "", IsSess: "", IsPlayer: "", IsMlu: "", Subs: "", CustomEventHeaders: "" } in Casablanca, Incom, Walrus, { OtherPlayerIds: "", DateOfBirth: "", ExperimentId: "", PlayerIdType: "", PlayerId: "", TitleIdType: "", TitleId: "", ReleaseType: "", Platform: "", MacAddress: "", DeviceIdMap: "", CustomEventHeaders: "" } in Contact, { _field_0x8ba422c0: "", _field_0x20609d58: "", Level: "", Platform: "", _field_0x5cc6c767: "", _field_0x029a4368: "", TitleIdType: "", GameType: "", _field_0xe4481c3f: "", _field_0x5288007c: "", PlayerId: "", _field_0x8077d26d: "", _field_0xe9089e0b: "", _field_0x7fb154a8: "", _field_0x5fb828fa: "", _field_0x7f69a752: "", _field_0xca9a4d85: "", _field_0x28005b18: "", _field_0xec28e176: "", _field_0xd0bfd449: "", TitleId: "", _field_0xfa7fc5c8: "", LevelName: "", _field_0xeafb639a: "" } in Dingo, { IsMlu: "", MacAddress: "", DateOfBirth: "", TitleIdType: "", modeType: "", GameType: "", GameMode: "", PlayerId: "", Subs: "", expInfo: "", OtherPlayerIds: "", Map: "", DeviceIdMap: "", Platform: "", LevelName: "", Level: "", IsSess: "", PlayerIdType: "", CustomEventHeaders: "", ClientIp: "", ExperimentId: "", ReleaseType: "", TitleId: "", IsPlayer: "" } in Dingo_1.0.32.5, { ExperimentId: "", Subs: "", Platform: "", Map: "", GameType: "", OtherPlayerIds: "", MacAddress: "", modeType: "", DateOfBirth: "", CustomEventHeaders: "", IsMlu: "", IsPlayer: "", TitleIdType: "", GameMode: "", IsSess: "", PlayerIdType: "", PlayerId: "", ReleaseType: "", Level: "", expInfo: "", ClientIp: "", LevelName: "", TitleId: "", DeviceIdMap: "" } in Glacier, { PlayerIdType: "", GameMode: "", DeviceIdMap: "", ModeType: "", CustomEventHeaders: "", Platform: "", MacAddress: "", OtherPlayerIds: "", Subs: "", Level: "", ClientIp: "", TitleId: "", ExpInfo: "", TitleIdType: "", IsSess: "", DateOfBirth: "", LevelName: "", IsPlayer: "", IsMlu: "", PlayerId: "", GameType: "", ReleaseType: "", Map: "", ExperimentId: "" } in Morrison, { OtherPlayerIds: "", Level: "", DateOfBirth: "", ExperimentId: "", PlayerIdType: "", PlayerId: "", TitleIdType: "", TitleId: "", ReleaseType: "", Platform: "", MacAddress: "", DeviceIdMap: "", CustomEventHeaders: "" } in PVZGW2, { DeviceIdMap: "", GameType: "", Map: "", ClientIp: "", Platform: "", IsSess: "", DateOfBirth: "", PlayerId: "", ReleaseType: "", Subs: "", TitleIdType: "", IsMlu: "", TitleId: "", GameMode: "", MacAddress: "", PlayerIdType: "", ExperimentId: "", LevelName: "", OtherPlayerIds: "", ModeType: "", Level: "", ExpInfo: "", IsPlayer: "", CustomEventHeaders: "" } in PVZGW3.<br/>
		/// </remarks>
		ITelemetrySDKPinEventHeaderConfig EventHeaderConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SessionHeaderConfig: 'TelemetrySDKPinSessionHeaderConfig' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { TitleId: "", EventType: "", MacAddress: "", BuildVersion: "", PlayerIdType: "", DeviceIdMap: "", PlayerId: "", ClientIp: "", Locale: "", IsMlu: "", Platform: "", ReleaseType: "", CustomSessionHeaders: "", Subs: "", TitleIdType: "" } in Beyond, FC25, FC26, Madden25, Talladega, { EventType: "", BuildVersion: "", Locale: "", CustomSessionHeaders: "", IsMlu: "", Subs: "", PlayerIdType: "", PlayerId: "", TitleIdType: "", TitleId: "", ReleaseType: "", Platform: "", MacAddress: "", DeviceIdMap: "" } in Casablanca, Incom, Walrus, { EventType: "", BuildVersion: "", Locale: "", CustomSessionHeaders: "", TitleIdType: "", TitleId: "", ReleaseType: "", Platform: "", MacAddress: "", DeviceIdMap: "" } in Contact, PVZGW2, { PlayerId: "", _field_0xe9089e0b: "", _field_0x3e661614: "", _field_0xca9a4d85: "", EventType: "", _field_0xfa7fc5c8: "", _field_0x029a4368: "", TitleId: "", _field_0x5288007c: "", _field_0x8077d26d: "", TitleIdType: "", _field_0x4239f597: "", _field_0x05947c0e: "", Platform: "", _field_0x28005b18: "" } in Dingo, { ReleaseType: "", PlayerId: "", EventType: "", DeviceIdMap: "", Locale: "", PlayerIdType: "", TitleIdType: "", MacAddress: "", TitleId: "", Platform: "", Subs: "", BuildVersion: "", IsMlu: "", CustomSessionHeaders: "", ClientIp: "" } in Dingo_1.0.32.5, { EventType: "", TitleIdType: "", Locale: "", MacAddress: "", IsMlu: "", PlayerIdType: "", DeviceIdMap: "", BuildVersion: "", ClientIp: "", ReleaseType: "", TitleId: "", Subs: "", Platform: "", CustomSessionHeaders: "", PlayerId: "" } in Glacier, { TitleIdType: "", Platform: "", Subs: "", ClientIp: "", ReleaseType: "", DeviceIdMap: "", EventType: "", CustomSessionHeaders: "", PlayerIdType: "", MacAddress: "", Locale: "", PlayerId: "", IsMlu: "", TitleId: "", BuildVersion: "" } in Morrison, { Subs: "", Locale: "", ReleaseType: "", PlayerIdType: "", IsMlu: "", CustomSessionHeaders: "", PlayerId: "", BuildVersion: "", Platform: "", EventType: "", TitleIdType: "", ClientIp: "", TitleId: "", MacAddress: "", DeviceIdMap: "" } in PVZGW3.<br/>
		/// </remarks>
		ITelemetrySDKPinSessionHeaderConfig SessionHeaderConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndPointConfig: 'TelemetrySDKPinEndPointConfig' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Talladega, Walrus.<br/>
		/// Default: { Environment: "", ServerAddress: "", ServerPort: 0 } in Beyond, FC25, FC26, Glacier, Madden25, Morrison, Talladega, { ServerAddress: "", ServerPort: 0, Environment: "" } in Casablanca, Contact, Incom, PVZGW2, PVZGW3, Walrus, { ServerAddress: "", Environment: "", ServerPort: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ITelemetrySDKPinEndPointConfig EndPointConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DevEndPointConfig: 'TelemetrySDKPinEndPointConfig' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Environment: "", ServerAddress: "", ServerPort: 0 } in Beyond.<br/>
		/// </remarks>
		ITelemetrySDKPinEndPointConfig DevEndPointConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// autoApplyPinConfigurations: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison, PVZGW3, Talladega.<br/>
		/// </remarks>
		bool autoApplyPinConfigurations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// logLevel: 'Int32' in Casablanca, Contact, Incom, PVZGW2, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, PVZGW2, Walrus.<br/>
		/// Default: 0 in Casablanca, Contact, Incom, PVZGW2, Walrus.<br/>
		/// </remarks>
		int logLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
