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
	/// PresenceEntitlementServiceData, declared in Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Talladega, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Talladega, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPresenceEntitlementServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// EntitlementQueries: 'EntitlementQuery[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IEntitlementQuery?> EntitlementQueries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
