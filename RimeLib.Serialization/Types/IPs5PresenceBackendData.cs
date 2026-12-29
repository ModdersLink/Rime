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
	/// Ps5PresenceBackendData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
	/// Default of PresenceBackendData.BackendType: -1073148507 in Beyond, Dingo, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPs5PresenceBackendData :
		IPresenceBackendData
	{
		/// <remarks>
		/// AgeSettings: 'Ps5AgeSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Default: { AgeOverrides: null, DefaultAgeRequirement: 0 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IPs5AgeSettings AgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendsActivityPollingInterval: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 15 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		uint FriendsActivityPollingInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NpUniversalDataSystemMemoryPoolSize: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 131072 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		int NpUniversalDataSystemMemoryPoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFriendsActivityPolling: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison.<br/>
		/// </remarks>
		bool EnableFriendsActivityPolling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendInviteWithoutCustomMessage: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool SendInviteWithoutCustomMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableActivityManager: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		bool EnableActivityManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiplayerPrivilegeNeeded: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool MultiplayerPrivilegeNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendInviteWithoutFirstPartyDialog: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool SendInviteWithoutFirstPartyDialog
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x289a0b3c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x289a0b3c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x420bb980: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x420bb980
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6a615300: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x6a615300
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x73534a1a: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x73534a1a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
