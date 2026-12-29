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
	/// PresenceBackendData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IPresenceBackendData :
		IAsset
	{
		/// <summary>
		/// The type of PresenceBackendData.BackendType, which differs between games.
		/// </summary>
		/// <remarks>
		/// OnlineBackend: 'OnlineBackend' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union BackendTypeUnion(OnlineBackend, int);

		/// <summary>
		/// The type of PresenceBackendData.Requests, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;PresenceRequest&gt;: 'PresenceRequest[]' from DAI, NFS12, Venice.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union RequestsUnion(IList<PresenceRequest>, IList<int>);

		/// <remarks>
		/// BackendType: 'OnlineBackend' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1833597145 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		BackendTypeUnion BackendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Requests: 'PresenceRequest[]' in DAI, NFS12, Venice, 'Int32[]' in MOHW.<br/>
		/// Flags: none in DAI, MOHW, NFS12, Venice.<br/>
		/// </remarks>
		RequestsUnion Requests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MDMId: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint MDMId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
