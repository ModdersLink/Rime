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
	/// AIFollowObjectSlotScoringData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IAIFollowObjectSlotScoringData
	{
		/// <remarks>
		/// SlotDistanceAdjustCostCurve: 'FloatCurve' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatCurve? SlotDistanceAdjustCostCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FutureOccludedCost: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 25.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float FutureOccludedCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FutureCollidingCost: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 25.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float FutureCollidingCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathDistToSlotCostCurve: 'FloatCurve' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatCurve? PathDistToSlotCostCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromAssignedSlotCostCurve: 'FloatCurve' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatCurve? DistanceFromAssignedSlotCostCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossFrontOfTargetCost: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float CrossFrontOfTargetCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossBehindTargetCost: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float CrossBehindTargetCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
