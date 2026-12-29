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
	/// TabletCommanderNetworkSoldierState, declared in PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITabletCommanderNetworkSoldierState
	{
		/// <summary>
		/// The type of TabletCommanderNetworkSoldierState.SoldierKit, which differs between games.
		/// </summary>
		/// <remarks>
		/// UIHudIcon: 'UIHudIcon' from PVZGW1.<br/>
		/// byte: 'UInt8' from Tunguska, Warsaw.<br/>
		/// </remarks>
		public union SoldierKitUnion(UIHudIcon, byte);

		/// <remarks>
		/// NetworkState: 'TabletCommanderNetworkState' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { Id: 0, X: 0, Y: 0, Rotation: 0 } in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ITabletCommanderNetworkState NetworkState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleId: 'UInt32' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint InVehicleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierKit: 'UIHudIcon' in PVZGW1, 'UInt8' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		SoldierKitUnion SoldierKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSquadLeader: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsSquadLeader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOnKillStreak: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsOnKillStreak
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHighValueTarget: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsHighValueTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFiring: 'Boolean' in PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: false in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
