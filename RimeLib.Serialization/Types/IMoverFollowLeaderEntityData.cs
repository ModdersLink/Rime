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
	/// MoverFollowLeaderEntityData, declared in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IMoverFollowLeaderEntityData :
		IEntityData
	{
		/// <remarks>
		/// FollowingParameters: 'FollowMoverSpec' in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Kingston, Morrison, PVZGW2, Pamplona, Talladega.<br/>
		/// Default: { formation: 0, followDistance: 1.0, arcSpread: 30.0 } in Casablanca, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Walrus, { formation: 0, followDistance: 1.0, arcSpread: 30.0, distanceToStartPreciseTracking: 3.0, pushThroughCrowdAtGoal: false } in Contact, { Formation: 0, followDistance: 1.0, arcSpread: 30.0 } in Dingo, { FollowDistance: 1.0, Formation: 0, arcSpread: 30.0 } in Dingo_1.0.32.5, { arcSpread: 30.0, Formation: 0, FollowDistance: 1.0 } in Glacier, Kingston, { arcSpread: 30.0, followDistance: 1.0, formation: 0 } in Morrison, { arcSpread: 30.0, formation: 0, followDistance: 1.0 } in Talladega.<br/>
		/// </remarks>
		IFollowMoverSpec FollowingParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlockId: 'UInt32' in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		uint FlockId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementOverride: 'MoverTuneOverride' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMoverTuneOverride? MovementOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
