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
	/// AIVehicleQueryAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAIVehicleQueryAsset :
		IAsset
	{
		/// <remarks>
		/// VehicleQuery: 'AIVehicleQuery' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SeatSpecs: null, DistanceToDestinationMin: 100.0, RequiredPathDistanceFractionTransport: 0.75, VehicleHealthPercentageMin: 20.0, MaxPathDistanceCombat: 20.0, DistanceToVehicleMax: 50.0, _field_0x08c879c5: 50.0, RequireSquadmate: false, IgnoreVehicleTeamReservationWhenHasHuman: false, AllowDriverlessForCombat: false, AllowDriverlessForNonCombat: true } in Glacier.<br/>
		/// </remarks>
		IAIVehicleQuery VehicleQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
