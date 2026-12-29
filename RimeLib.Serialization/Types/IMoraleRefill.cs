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
	/// MoraleRefill, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IMoraleRefill
	{
		/// <remarks>
		/// RefillCurve: 'FloatCurve' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IFloatCurve? RefillCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayAfterDecrease: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 3.0 in Casablanca.<br/>
		/// </remarks>
		float DelayAfterDecrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefillMultipliers: 'MoraleRefillMultipliers' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { SquadLeaderAlive: 1.0, FriendliesNearby: 1.0, FriendlyNearbyRadius: 10.0 } in Casablanca.<br/>
		/// </remarks>
		IMoraleRefillMultipliers RefillMultipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
