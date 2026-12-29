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
	/// EntitlementSettings, declared in Beyond, Contact, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// Default of SystemSettings.Name: "Entitlement" in Contact.<br/>
	/// </remarks>
	public interface IEntitlementSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Settings: 'EntitlementSettingsAsset' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IEntitlementSettingsAsset? Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementQueries: 'EntitlementQuery[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IEntitlementQuery?> EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
