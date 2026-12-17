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

/// <summary>VehicleStateTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleStateTriggerEntityData : ITriggerEntityData
{
	bool AllowAiToEnterAllSeats { get; set; }
	bool AllowHumanToEnterAllSeats { get; set; }
	bool BanAiFromSpecificSeat { get; set; }
	uint BulletCount { get; set; }
	bool CheckHealthGreaterOrEqual { get; set; }
	float DestructionRadius { get; set; }
	uint HealthToCheck { get; set; }
	uint HealthToSet { get; set; }
	float LockAmount { get; set; }
	bool RestrictHumanToSpecificSeat { get; set; }
	uint SeatSpecificIndexForAi { get; set; }
	uint SeatSpecificIndexForHuman { get; set; }
	bool ShouldDestroyBangers { get; set; }
	bool ShouldDestroyVehicles { get; set; }
	bool TriggerCriticalOnHealthSet { get; set; }
	/// <summary>In Warsaw.</summary>
	uint VehicleSeatIndex { get; set; }
}
