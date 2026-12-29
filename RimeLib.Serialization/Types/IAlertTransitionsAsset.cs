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
	/// AlertTransitionsAsset, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAlertTransitionsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// EvaluationData: 'AIAnimationEvaluationData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIAnimationEvaluationData? EvaluationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distances: 'AlertDistanceDefinition' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { AlertDistanceNear: 10.0, AlertDistanceMedium: 35.0 } in Casablanca.<br/>
		/// </remarks>
		IAlertDistanceDefinition Distances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlertTransitions: 'AlertTransitionVariation[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IAlertTransitionVariation> AlertTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
