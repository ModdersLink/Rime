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
	/// JammingComponentData, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IJammingComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// SmokeJamming: 'SmokeJammingData' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MaxRadius: 15.0, MinRadius: 4.0, JammingTime: 5.0, TargetUpdateTime: 0.5, EnableSmokeJamming: true, JammingPositionIsLocationDependent: false, ReportJammedBasedOnStartPosition: true } in Casablanca, Havana, Tunguska, Warsaw, { JammingTime: 5.0, MaxRadius: 15.0, MinRadius: 4.0, TargetUpdateTime: 0.5, EnableSmokeJamming: true, JammingPositionIsLocationDependent: false, ReportJammedBasedOnStartPosition: true } in Venice.<br/>
		/// </remarks>
		ISmokeJammingData SmokeJamming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirMissileJamming: 'AirMissileJammingData' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: { MaxRadius: 15.0, MinRadius: 0.0, Theta: 90.0, Phi: 90.0, MinTurnSpeed: 1.0, MaxTurnSpeed: 1.0, QuietModeProbability: 0.1, QuietModeTime: 5.0, JammingTime: 10.0, TurnCalculationTime: 1.0, UpdateJammingPositionTime: 0.5, EnableAirMissileJamming: false } in Casablanca, Havana, Tunguska, Warsaw, { MinTurnSpeed: 1.0, MaxRadius: 15.0, MinRadius: 0.0, Theta: 90.0, Phi: 90.0, UpdateJammingPositionTime: 0.5, MaxTurnSpeed: 1.0, QuietModeProbability: 0.1, QuietModeTime: 5.0, JammingTime: 10.0, TurnCalculationTime: 1.0, EnableAirMissileJamming: false } in Venice.<br/>
		/// </remarks>
		IAirMissileJammingData AirMissileJamming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
