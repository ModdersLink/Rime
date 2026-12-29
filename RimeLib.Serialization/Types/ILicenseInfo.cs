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
	/// LicenseInfo, declared in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILicenseInfo
	{
		/// <summary>
		/// The type of LicenseInfo.NucleusEntitlements, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;INucleusEntitlementInfo&gt;: 'NucleusEntitlementInfo[]' from Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IList&lt;string&gt;: 'CString[]' from Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		public union NucleusEntitlementsUnion(IList<INucleusEntitlementInfo>, IList<string>);

		/// <remarks>
		/// FirstPartyEntitlements: 'CString[]' in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<string> FirstPartyEntitlements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NucleusEntitlements: 'NucleusEntitlementInfo[]' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'CString[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		NucleusEntitlementsUnion NucleusEntitlements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: "" in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentEntitlements: 'CString[]' in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Excalibur, Incom, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<string> ContentEntitlements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Platform: 'GamePlatform' in Beyond, Casablanca, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 11 in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, 7 in Casablanca, Incom, Walrus, 8 in PVZGW3, Roboto, 9 in Tunguska.<br/>
		/// </remarks>
		GamePlatform Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Licenses: 'CString[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<string> Licenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientOnly: 'Boolean' in Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, DAI, Genesis, Havana, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ClientOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StagingPlatform: 'GamePlatform' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: 3 in Venice.<br/>
		/// </remarks>
		GamePlatform StagingPlatform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowStaging: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool AllowStaging
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
