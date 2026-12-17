///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>TicketCounterEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITicketCounterEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	TicketDecreaseType DecreaseTickets { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool FastBleedWhenAllFlagsControlledByEnemy { get; set; }
	/// <summary>In Warsaw.</summary>
	bool GameModeCounterModifierAllowed { get; set; }
	bool HaltTicketLossOnEqualPointCount { get; set; }
	int InitialTicketCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsActive { get; set; }
	/// <summary>In Warsaw.</summary>
	float NumberOfTicketsToDecrement { get; set; }
	bool ResetCapturePointsOnReset { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	bool SetBestSquadSpawner { get; set; }
	bool SpawnAlwaysAllowed { get; set; }
	TeamId TeamId { get; set; }
	int TicketLossPerMin { get; set; }
	int TicketLossStart { get; set; }
	int TicketLossWhenLostAll { get; set; }
	int TicketLossWhenLostAllControlsPoint { get; set; }
	List<ITicketCountPercentage> TicketPercentages { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
