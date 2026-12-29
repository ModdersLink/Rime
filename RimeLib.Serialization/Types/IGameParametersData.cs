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
	/// GameParametersData, declared in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IGameParametersData :
		IAsset
	{
		/// <remarks>
		/// ServerName: 'CString' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameType: 'PersistenceGameType' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		PersistenceGameType GameType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueCapacity: 'UInt32' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint QueueCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mod: 'UInt32' in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint Mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpectators: 'UInt32' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MaxSpectators
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMaxPlayers: 'UInt32' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Incom, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Incom, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Incom, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint DefaultMaxPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameTopology: 'GameNetworkTopology' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GameNetworkTopology GameTopology
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeerMode: 'GamePeer2PeerMode' in Contact, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Contact, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GamePeer2PeerMode PeerMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoipTopology: 'GameNetworkTopology' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GameNetworkTopology VoipTopology
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attributes: 'GameAttributeData[]' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IGameAttributeData> Attributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoleConfiguration: 'GameRoleInformation[]' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IGameRoleInformation?> RoleConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Teams: 'Int32' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Havana, Incom, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Havana, Incom, PVZGW2, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Havana, Incom, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		int Teams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenToInvites: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool OpenToInvites
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenToMatchmaking: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool OpenToMatchmaking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenToJoinByPlayer: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool OpenToJoinByPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenToBrowsing: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: true in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool OpenToBrowsing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ranked: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Ranked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HostMigratable: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Incom, PVZGW1, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Incom, PVZGW1, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Incom, PVZGW1, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		bool HostMigratable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoinInProgressSupported: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool JoinInProgressSupported
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAnyReputation: 'Boolean' in Contact, Dingo_1.0.32.5, Excalibur, Havana, Incom, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Excalibur, Havana, Incom, Roboto, Talladega, Tunguska, Walrus, Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Contact, Dingo_1.0.32.5, Excalibur, Havana, Incom, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		bool AllowAnyReputation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Role: 'CString' in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, LayoutImmutable in Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Excalibur, Incom, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		string Role
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5fae8dbb: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x5fae8dbb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x24cea473: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x24cea473
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5bd77020: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x5bd77020
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa0ab8467: 'GameNetworkTopology' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		GameNetworkTopology _field_0xa0ab8467
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mod: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint mod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x675474a3: 'GameNetworkTopology' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		GameNetworkTopology _field_0x675474a3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x780b8883: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x780b8883
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe48186d6: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xe48186d6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8f1a0227: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0x8f1a0227
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb79647ac: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xb79647ac
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1e03a68b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x1e03a68b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfc98fef7: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xfc98fef7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2ee487b8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x2ee487b8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb76ac263: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xb76ac263
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x17f9e454: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x17f9e454
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbd94bacd: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xbd94bacd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x899316d8: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x899316d8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateQueueCapacityOnReset: 'Boolean' in Dingo_1.0.32.5, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Blittable | LayoutImmutable in Excalibur, Roboto, Talladega.<br/>
		/// Default: true in Dingo_1.0.32.5, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		bool UpdateQueueCapacityOnReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendsBypassClosedToJoinByPlayer: 'Boolean' in Dingo_1.0.32.5, Excalibur, Incom, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Blittable | LayoutImmutable in Excalibur, Incom, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// Default: true in Dingo_1.0.32.5, Excalibur, Incom, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool FriendsBypassClosedToJoinByPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicReputationRequirement: 'Boolean' in Dingo_1.0.32.5, Excalibur, Havana, Incom, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Blittable | LayoutImmutable in Excalibur, Havana, Incom, Roboto, Talladega, Walrus.<br/>
		/// Default: false in Dingo_1.0.32.5, Excalibur, Havana, Incom, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool DynamicReputationRequirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisconnectReservation: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool DisconnectReservation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAllowedCapacity: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 70 in Incom, Walrus.<br/>
		/// </remarks>
		uint MaxAllowedCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamCount: 'UInt32' in Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0 in Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		uint TeamCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
