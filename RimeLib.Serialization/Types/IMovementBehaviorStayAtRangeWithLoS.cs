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
	/// MovementBehaviorStayAtRangeWithLoS, declared in Contact, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2.<br/>
	/// Default of MovementBehavior.Name: "Stay at Range w/LOS" in PVZGW2.<br/>
	/// </remarks>
	public interface IMovementBehaviorStayAtRangeWithLoS :
		IMovementBehaviorLOS,
		IPVZMovementBehavior
	{
		/// <summary>
		/// The type of MovementBehaviorStayAtRangeWithLoS.Range, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatProvider?: 'FloatProvider' from Contact.<br/>
		/// IBTOverrideField_Float?: 'BTOverrideField_Float' from PVZGW2.<br/>
		/// </remarks>
		public union RangeUnion(IFloatProvider?, IBTOverrideField_Float?);

		/// <remarks>
		/// Range: 'FloatProvider' in Contact, 'BTOverrideField_Float' in PVZGW2.<br/>
		/// Flags: none in Contact, PVZGW2.<br/>
		/// </remarks>
		RangeUnion Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAt: 'StayAtType' in Contact, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: 0 in Contact, PVZGW2.<br/>
		/// </remarks>
		StayAtType StayAt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationType: 'MovementBehaviorOrientationType' in Contact, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: 0 in Contact, PVZGW2.<br/>
		/// </remarks>
		MovementBehaviorOrientationType OrientationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumLookupAngleRad: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float MaximumLookupAngleRad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubdivisionsOfLookupAngle: 'Int32' in Contact, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: 4 in Contact, PVZGW2.<br/>
		/// </remarks>
		int SubdivisionsOfLookupAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeModifier: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 1.0 in PVZGW2.<br/>
		/// </remarks>
		float RangeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePeriod: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0.5 in PVZGW2.<br/>
		/// </remarks>
		new float UpdatePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumLookupAngle: 'Int32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 90 in PVZGW2.<br/>
		/// </remarks>
		int MaximumLookupAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
