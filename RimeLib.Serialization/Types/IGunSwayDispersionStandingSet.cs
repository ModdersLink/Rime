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
	/// GunSwayDispersionStandingSet, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGunSwayDispersionStandingSet
	{
		/// <remarks>
		/// Stationary: 'GunSwayDispersionAngleSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { MinAngle: 0.1, MaxAngle: 1.0 } in Casablanca, { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } } in Glacier, { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionAngleSet Stationary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Moving: 'GunSwayDispersionAngleSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { MinAngle: 0.1, MaxAngle: 1.0 } in Casablanca, { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } } in Glacier, { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionAngleSet Moving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpingSprinting: 'GunSwayDispersionAngleSet' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, none in Glacier, Kingston.<br/>
		/// Default: { MinAngle: 0.1, MaxAngle: 1.0 } in Casablanca, { MinAngle: 0.1, MaxAngle: 1.0, GunSwayDispersionAngleSetAggregateReference: { Item: null } } in Glacier, { GunSwayDispersionAngleSetAggregateReference: { Item: null }, MinAngle: 0.1, MaxAngle: 1.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionAngleSet JumpingSprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayDispersionStandingSetAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt GunSwayDispersionStandingSetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
