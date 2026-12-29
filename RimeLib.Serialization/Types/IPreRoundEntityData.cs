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
	/// PreRoundEntityData, declared in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IPreRoundEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <summary>
		/// The type of PreRoundEntityData.RoundRestartCountdown, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// uint: 'UInt32' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union RoundRestartCountdownUnion(int, uint);

		/// <remarks>
		/// RoundMaxPlayerCount: 'Int32' in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 8 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int RoundMaxPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundMinPlayerCount: 'Int32' in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 4 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int RoundMinPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundRestartCountdown: 'Int32' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw, 5 in NFS12.<br/>
		/// </remarks>
		RoundRestartCountdownUnion RoundRestartCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundLockdownCountdown: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int RoundLockdownCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableStatsOnDisable: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool EnableStatsOnDisable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreRoundAllowed: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool PreRoundAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnShutdownReturnToPreRound: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool OnShutdownReturnToPreRound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ready: 'Boolean' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool Ready
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NeededPlayersReadyCount_TwoTeams: 'Boolean' in Casablanca, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool NeededPlayersReadyCount_TwoTeams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundStartPlayerCount: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int RoundStartPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundStartCountdown: 'UInt32' in MOHW, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12.<br/>
		/// Default: 5 in NFS12.<br/>
		/// </remarks>
		uint RoundStartCountdown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoundRestartPlayerCount: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int RoundRestartPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
