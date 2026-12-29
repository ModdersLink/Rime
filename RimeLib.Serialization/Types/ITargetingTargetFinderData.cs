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
	/// TargetingTargetFinderData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ITargetingTargetFinderData :
		IDataContainer
	{
		/// <remarks>
		/// TargetingDistance: 'TargetingDistanceData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { LowBoundDistance: 25.0, LowBoundFOV: 25.0, HighBoundDistance: 80.0, HighBoundFOV: 5.0 } in Contact.<br/>
		/// </remarks>
		ITargetingDistanceData TargetingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsiderTargetBlockers: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? ConsiderTargetBlockers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AcquisitionWeights: 'TargetingTargetFinderWeightData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ITargetingTargetFinderWeightData?> AcquisitionWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LossWeights: 'TargetingTargetFinderWeightData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ITargetingTargetFinderWeightData?> LossWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDistinctLossWeights: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool UseDistinctLossWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
