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
	/// AIMoraleData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAIMoraleData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Bounds: 'MoraleBounds' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MinMorale: 0.0, MaxMorale: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IMoraleBounds Bounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Refill: 'MoraleRefill' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { RefillCurve: null, DelayAfterDecrease: 3.0, RefillMultipliers: { SquadLeaderAlive: 1.0, FriendliesNearby: 1.0, FriendlyNearbyRadius: 10.0 } } in Casablanca.<br/>
		/// </remarks>
		IMoraleRefill Refill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// States: 'MoraleState[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IMoraleState> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateDecreaseCompromisesCurrentCover: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool StateDecreaseCompromisesCurrentCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
