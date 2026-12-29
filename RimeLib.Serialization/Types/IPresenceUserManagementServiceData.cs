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
	/// PresenceUserManagementServiceData, declared in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IPresenceUserManagementServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// PermissionsToCheck: 'UserOnlinePermissions[]' in Beyond, Incom, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Incom, Roboto, Talladega.<br/>
		/// </remarks>
		IList<UserOnlinePermissions> PermissionsToCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameBrowserConfigName: 'CString' in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto, Talladega.<br/>
		/// Default: "" in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto, Talladega.<br/>
		/// </remarks>
		string GameBrowserConfigName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveFrequency: 'Int32' in Beyond, Contact, Incom, PVZGW2, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Incom, PVZGW2, Roboto, Talladega.<br/>
		/// Default: 900 in Beyond, Contact, Incom, PVZGW2, Roboto, Talladega.<br/>
		/// </remarks>
		int RemoveFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
