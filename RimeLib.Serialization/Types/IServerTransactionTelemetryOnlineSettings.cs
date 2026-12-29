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
	/// ServerTransactionTelemetryOnlineSettings, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IServerTransactionTelemetryOnlineSettings
	{
		/// <summary>
		/// The type of ServerTransactionTelemetryOnlineSettings.EnabledCategories, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;string&gt;: 'CString[]' from PVZGW1.<br/>
		/// IList&lt;ITelemetryOnlineSettingsPair&gt;: 'TelemetryOnlineSettingsPair[]' from PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union EnabledCategoriesUnion(IList<string>, IList<ITelemetryOnlineSettingsPair>);

		/// <summary>
		/// The type of ServerTransactionTelemetryOnlineSettings.DisabledEvents, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;string&gt;: 'CString[]' from PVZGW1.<br/>
		/// IList&lt;ITelemetryOnlineSettingsPair&gt;: 'TelemetryOnlineSettingsPair[]' from PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union DisabledEventsUnion(IList<string>, IList<ITelemetryOnlineSettingsPair>);

		/// <remarks>
		/// EnabledCategories: 'CString[]' in PVZGW1, 'TelemetryOnlineSettingsPair[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		EnabledCategoriesUnion EnabledCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledEvents: 'CString[]' in PVZGW1, 'TelemetryOnlineSettingsPair[]' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DisabledEventsUnion DisabledEvents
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
		/// EnableNonPlayerEvents: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool EnableNonPlayerEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerEvents: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool EnablePlayerEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerStates: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool EnablePlayerStates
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
		/// EnableNonPlayerEventsLicenseOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string EnableNonPlayerEventsLicenseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerEventsLicenseOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string EnablePlayerEventsLicenseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePlayerStatesLicenseOverride: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string EnablePlayerStatesLicenseOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
