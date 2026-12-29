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
	/// GunSwayStanceChangePenalties, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IGunSwayStanceChangePenalties
	{
		/// <remarks>
		/// Unzoomed: 'GunSwayStanceChangePenaltySet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Blittable in Kingston.<br/>
		/// Default: { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 } } in Casablanca, { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, GunSwayStanceChangePenaltySetAggregateReference: { Item: null } } in Glacier, { ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwayStanceChangePenaltySet Unzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'GunSwayStanceChangePenaltySet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Blittable in Kingston.<br/>
		/// Default: { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 } } in Casablanca, { StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0, GunSwayStanceChangePenaltyAggregateReference: { Item: null } }, GunSwayStanceChangePenaltySetAggregateReference: { Item: null } } in Glacier, { ProneToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, ProneToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToStand: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToCrouch: { MinAngleOffset: 0.0, Duration: 0.0 }, StandToProne: { MinAngleOffset: 0.0, Duration: 0.0 }, CrouchToProne: { MinAngleOffset: 0.0, Duration: 0.0 } } in Kingston.<br/>
		/// </remarks>
		IGunSwayStanceChangePenaltySet Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayStanceChangePenaltiesAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayStanceChangePenaltiesAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
