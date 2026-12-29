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
	/// GunSwayDispersionStances, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwayDispersionStances
	{
		/// <remarks>
		/// Standing: 'GunSwayDispersionStandingSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0 } } in Casablanca, { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, JumpingSprinting: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionStandingSetAggregateReference: { Item: null } } in Glacier, { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, JumpingSprinting: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionStandingSetAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionStandingSet Standing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Crouching: 'GunSwayDispersionNonStandingSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } } in Casablanca, { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } } in Glacier, { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionNonStandingSet Crouching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prone: 'GunSwayDispersionNonStandingSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { Stationary: { MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { MinAngle: 0.1, MaxAngle: 1.0 } } in Casablanca, { Stationary: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, Moving: { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } } in Glacier, { Stationary: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, Moving: { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 }, GunSwayDispersionNonStandingSetAggregateReference: { Item: null } } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionNonStandingSet Prone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayDispersionStancesAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayDispersionStancesAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
