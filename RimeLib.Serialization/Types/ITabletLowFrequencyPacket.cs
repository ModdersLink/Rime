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
	/// TabletLowFrequencyPacket, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface ITabletLowFrequencyPacket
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
		/// FriendlyDeadSoldierList: 'TabletNetworkSoldierState[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletNetworkSoldierState> FriendlyDeadSoldierList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveList: 'TabletObjective[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletObjective> ObjectiveList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadRequestList: 'TabletSquadRequest[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletSquadRequest> SquadRequestList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapMarkerList: 'TabletMapMarker[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITabletMapMarker> MapMarkerList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tickets: 'TabletTickets' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { FriendTickets: 0, FriendMaxTickets: 0, EnemyTickets: 0, EnemyMaxTickets: 0 } in Havana.<br/>
		/// </remarks>
		ITabletTickets Tickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MutinyState: 'TabletMutinyState' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MutinyTreshold: 0.0, MutinyDuration: 0, ActiveSquadCount: 0, NegativeRatingCount: 0 } in Havana.<br/>
		/// </remarks>
		ITabletMutinyState MutinyState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundTimeSeconds: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint RoundTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadPoints: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint SquadPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreRoundPlayerReadyCount: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint PreRoundPlayerReadyCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreRoundRestartTime: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint PreRoundRestartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
