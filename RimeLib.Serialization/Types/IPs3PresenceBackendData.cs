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
	/// Ps3PresenceBackendData, declared in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPs3PresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// CommunicationId: 'CString' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string CommunicationId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunicationSignature: 'CString' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string CommunicationSignature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentalLockAgeSettings: 'Ps3ParentalLockAgeSettings[]' in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IPs3ParentalLockAgeSettings> ParentalLockAgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServiceSettings: 'Ps3ServiceSettings[]' in Casablanca, Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IPs3ServiceSettings> ServiceSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkuSettings: 'Ps3SkuSettings[]' in DAI, MOHW, Venice.<br/>
		/// Flags: none in DAI, MOHW, Venice.<br/>
		/// </remarks>
		IList<IPs3SkuSettings> SkuSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentalLockOverrides: 'Ps3ParentalLockOverrideSettings[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IPs3ParentalLockOverrideSettings> ParentalLockOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
