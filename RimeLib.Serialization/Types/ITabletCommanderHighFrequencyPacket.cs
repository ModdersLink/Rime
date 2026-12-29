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
	/// TabletCommanderHighFrequencyPacket, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderHighFrequencyPacket
	{
		/// <remarks>
		/// PacketBase: 'TabletCommanderPacketBase' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { PacketType: 0, ServerTime: 0.0, PacketFrequency: 0 } in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITabletCommanderPacketBase PacketBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlySquadList: 'TabletCommanderHighFrequencyFriendlySquad[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderHighFrequencyFriendlySquad> FriendlySquadList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyVehicleList: 'TabletCommanderNetworkVehicleState[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderNetworkVehicleState> FriendlyVehicleList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyTomahawkList: 'TabletCommanderNetworkState[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderNetworkState> FriendlyTomahawkList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemySoldierList: 'TabletCommanderNetworkSoldierState[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderNetworkSoldierState> SpottedEnemySoldierList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyVehicleList: 'TabletCommanderNetworkVehicleState[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderNetworkVehicleState> SpottedEnemyVehicleList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyTomahawkList: 'TabletCommanderNetworkState[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderNetworkState> SpottedEnemyTomahawkList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObliterationBomb: 'TabletCommanderNetworkBombState[]' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<ITabletCommanderNetworkBombState> ObliterationBomb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
