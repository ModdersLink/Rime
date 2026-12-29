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
	/// TelemetryOnlineSettings, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITelemetryOnlineSettings
	{
		/// <remarks>
		/// MetricsSettings: 'MetricsTelemetryOnlineSettings' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { EnabledRealms: null, EnabledDisabledEvents: null, EnableTelemetry: false } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMetricsTelemetryOnlineSettings MetricsSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeerHostedServerTransactionSettings: 'ServerTransactionTelemetryOnlineSettings' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true } in PVZGW1, { EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true } in PVZGW2, { EnabledCategories: null, DisabledEvents: null, EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnableNonPlayerEvents: true, EnablePlayerStates: true, EnableTelemetry: false, EnablePlayerEvents: true } in PVZGW3.<br/>
		/// </remarks>
		IServerTransactionTelemetryOnlineSettings PeerHostedServerTransactionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DedicatedServerTransactionSettings: 'ServerTransactionTelemetryOnlineSettings' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true } in PVZGW1, { EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnabledCategories: null, DisabledEvents: null, EnableTelemetry: false, EnableNonPlayerEvents: true, EnablePlayerEvents: true, EnablePlayerStates: true } in PVZGW2, { EnabledCategories: null, DisabledEvents: null, EnableTelemetryLicenseOverride: "", EnableNonPlayerEventsLicenseOverride: "", EnablePlayerStatesLicenseOverride: "", EnablePlayerEventsLicenseOverride: "", EnableNonPlayerEvents: true, EnablePlayerStates: true, EnableTelemetry: false, EnablePlayerEvents: true } in PVZGW3.<br/>
		/// </remarks>
		IServerTransactionTelemetryOnlineSettings DedicatedServerTransactionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DownloadSettings: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool DownloadSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTelemetry: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool EnableTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DownloadSettingsLicenseOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string DownloadSettingsLicenseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTelemetryLicenseOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string EnableTelemetryLicenseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransactionLogSettingsPrefix: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string TransactionLogSettingsPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSecondsBetweenMemoryMetricUpdates: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 600 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		int NumSecondsBetweenMemoryMetricUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompressTransactions: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool CompressTransactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TelemetryContextRefreshPeriodSeconds: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 300 in PVZGW3.<br/>
		/// </remarks>
		int TelemetryContextRefreshPeriodSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
