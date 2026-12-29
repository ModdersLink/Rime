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
	/// TicketCounterEntityData, declared in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ITicketCounterEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// TeamId: 'TeamId' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 1 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketLossWhenLostAll: 'Int32' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 9999 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TicketLossWhenLostAll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketLossWhenLostAllControlsPoint: 'Int32' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 9999 in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TicketLossWhenLostAllControlsPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketLossPerMin: 'Int32' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 10 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TicketLossPerMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketPercentages: 'TicketCountPercentage[]' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ITicketCountPercentage> TicketPercentages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketLossStart: 'Int32' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int TicketLossStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialTicketCount: 'Int32' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int InitialTicketCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreaseTickets: 'TicketDecreaseType' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TicketDecreaseType DecreaseTickets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTicketLossWhenLostAll: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool EnableTicketLossWhenLostAll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetBestSquadSpawner: 'Boolean' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool SetBestSquadSpawner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HaltTicketLossOnEqualPointCount: 'Boolean' in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool HaltTicketLossOnEqualPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnAlwaysAllowed: 'Boolean' in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool SpawnAlwaysAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsActive: 'Boolean' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool IsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetCapturePointsOnReset: 'Boolean' in Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in Havana, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool ResetCapturePointsOnReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketLossForKill: 'Int32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		int TicketLossForKill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rules: 'TicketCounterRules' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		TicketCounterRules Rules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreAI: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool IgnoreAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreAIVictims: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool IgnoreAIVictims
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfTicketsToDecrement: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 1.0 in Warsaw.<br/>
		/// </remarks>
		float NumberOfTicketsToDecrement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeCounterModifierAllowed: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: true in Warsaw.<br/>
		/// </remarks>
		bool GameModeCounterModifierAllowed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastBleedWhenAllFlagsControlledByEnemy: 'Boolean' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: false in Warsaw.<br/>
		/// </remarks>
		bool FastBleedWhenAllFlagsControlledByEnemy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
