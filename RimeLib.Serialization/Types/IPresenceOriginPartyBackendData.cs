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
	/// PresenceOriginPartyBackendData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
	/// Default of PresenceBackendData.BackendType: -1234980641 in Beyond, Dingo, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IPresenceOriginPartyBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// PartyType: 'OriginPartyType' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		OriginPartyType PartyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
