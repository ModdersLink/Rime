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
	/// PresenceDurangoPartyBackendData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
	/// Default of PresenceBackendData.BackendType: -1234980641 in Beyond, Dingo, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IPresenceDurangoPartyBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// PartySessionTemplate: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Roboto, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		string PartySessionTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyInviteContext: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Roboto, Talladega, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "party" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		string PartyInviteContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentActivity: 'DurangoCurrentActivity' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		DurangoCurrentActivity CurrentActivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoCreateParty: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, Roboto, Walrus.<br/>
		/// </remarks>
		bool AutoCreateParty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
