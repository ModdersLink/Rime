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
	/// OriginPresenceBackendData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of PresenceBackendData.BackendType: -1073148507 in Beyond, Dingo, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IOriginPresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// CommerceCategories: 'CString[]' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<string> CommerceCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InviteTimeout: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 10000 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint InviteTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RobustStartupPortAdjustment: 'UInt16' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 7 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Morrison, 0 in Kingston, Talladega.<br/>
		/// </remarks>
		ushort RobustStartupPortAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RobustStartup: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Morrison, false in Kingston, Talladega.<br/>
		/// </remarks>
		bool RobustStartup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderageUserAllowOnline: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Talladega, true in Incom.<br/>
		/// </remarks>
		bool UnderageUserAllowOnline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartOnThread: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Morrison, false in Kingston, Talladega.<br/>
		/// </remarks>
		bool StartOnThread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecretKey: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string SecretKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Timeout: 'Int32' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: 10000 in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		int Timeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InviteAcceptTimeout: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 25000 in Casablanca.<br/>
		/// </remarks>
		int InviteAcceptTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyType: 'OriginPartyType' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		OriginPartyType PartyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartySupportEnabled: 'Boolean' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool PartySupportEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAchievements: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DisableAchievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentId: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string ContentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiplayerId: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string MultiplayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleSecret: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string TitleSecret
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x148174f0: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x148174f0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x98da8164: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x98da8164
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginTitle: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string OriginTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginContentId: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string OriginContentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginMultiplayerId: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string OriginMultiplayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginLanguage: 'CString' in MOHW.<br/>
		/// Flags: LayoutImmutable in MOHW.<br/>
		/// Default: "" in MOHW.<br/>
		/// </remarks>
		string OriginLanguage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
