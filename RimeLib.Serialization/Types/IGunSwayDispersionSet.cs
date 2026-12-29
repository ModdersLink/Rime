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
	/// GunSwayDispersionSet, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwayDispersionSet
	{
		/// <remarks>
		/// Unzoomed: 'GunSwayDispersionStances' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0 } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } } } in Casablanca, { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } } in Glacier, { Standing: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionStances Unzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'GunSwayDispersionStances' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0 } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } } } in Casablanca, { Standing: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } } in Glacier, { Standing: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionStandingSetAggregateReference: { Item: null } }, Crouching: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, Prone: { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } }, GunSwayDispersionStancesAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionStances Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayDispersionSetAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayDispersionSetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
