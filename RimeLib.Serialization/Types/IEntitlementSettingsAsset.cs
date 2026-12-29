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
	/// EntitlementSettingsAsset, declared in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IEntitlementSettingsAsset :
		IAsset
	{
		/// <remarks>
		/// EntitlementConfig: 'EntitlementConfigData' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { Groups: null, PageSize: 100 } in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IEntitlementConfigData EntitlementConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementOriginConfig: 'EntitlementOriginConfigData' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { Groups: null, TagName: "" } in Beyond, Excalibur, Incom, PVZGW3, Roboto, Talladega, Walrus, { TagName: "", Groups: null } in Morrison.<br/>
		/// </remarks>
		IEntitlementOriginConfigData EntitlementOriginConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitlementsInfoList: 'EntitlementInfo[]' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IEntitlementInfo> EntitlementsInfoList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LicenseConfig: 'LicenseConfiguration' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { Licenses: null } in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ILicenseConfiguration LicenseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
