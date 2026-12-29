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
	/// TabletHighFrequencyPacket, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface ITabletHighFrequencyPacket
	{
		/// <remarks>
		/// PacketBase: 'TabletPacketBase' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { PacketType: 0, ServerTime: 0.0, PacketFrequency: 0 } in Havana.<br/>
		/// </remarks>
		ITabletPacketBase PacketBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlySquadList: 'TabletHighFrequencyFriendlySquad[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletHighFrequencyFriendlySquad> FriendlySquadList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FriendlyVehicleList: 'TabletNetworkVehicleState[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletNetworkVehicleState> FriendlyVehicleList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemySoldierList: 'TabletNetworkSoldierState[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletNetworkSoldierState> SpottedEnemySoldierList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottedEnemyVehicleList: 'TabletNetworkVehicleState[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletNetworkVehicleState> SpottedEnemyVehicleList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
