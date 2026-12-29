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
	/// FollowMoverSpec, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Jupiter, Kingston, Morrison, PVZGW2, Pamplona, Talladega, Blittable | Homogeneous | ValueType in Casablanca, Incom, PVZGW3, Walrus.<br/>
	/// </remarks>
	public interface IFollowMoverSpec
	{
		/// <remarks>
		/// Formation: 'FollowFormation' in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		FollowFormation Formation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowDistance: 'Float32' in Beyond, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Kingston, Blittable in Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		float FollowDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArcSpread: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 30.0 in Beyond.<br/>
		/// </remarks>
		float ArcSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushThroughCrowdAtGoal: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool PushThroughCrowdAtGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoalUpdateDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 3.0 in Beyond.<br/>
		/// </remarks>
		float GoalUpdateDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// formation: 'FollowFormation' in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// </remarks>
		FollowFormation formation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// followDistance: 'Float32' in Casablanca, Contact, DAI, Dingo, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo.<br/>
		/// Default: 1.0 in Casablanca, Contact, DAI, Dingo, Genesis, Incom, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, 0.0 in Jupiter.<br/>
		/// </remarks>
		float followDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// arcSpread: 'Float32' in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Jupiter, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 30.0 in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Genesis, Glacier, Incom, Kingston, Morrison, PVZGW2, PVZGW3, Pamplona, Talladega, Walrus, 0.0 in Jupiter.<br/>
		/// </remarks>
		float arcSpread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// distanceToStartPreciseTracking: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 3.0 in Contact.<br/>
		/// </remarks>
		float distanceToStartPreciseTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pushThroughCrowdAtGoal: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool pushThroughCrowdAtGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
