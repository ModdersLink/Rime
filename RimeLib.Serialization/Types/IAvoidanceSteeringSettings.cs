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
	/// AvoidanceSteeringSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IAvoidanceSteeringSettings :
		ILocomotionStateSettings
	{
		/// <remarks>
		/// SettingsData: 'AvoidanceData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { TimeToConsider: 1.4, ObsticalWidth: 0.4, BehaviourTowardsPlayers: 1, AvoidanceConeWidth: 0.2, MaxRepulsionWeight: 0.7, RepulsionGainRate: 0.4, RepulsionDecayRate: 0.15, AvoidsWeaponsFire: true } in Incom, Walrus.<br/>
		/// </remarks>
		IAvoidanceData SettingsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
