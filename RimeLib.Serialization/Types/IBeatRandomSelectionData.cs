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
	/// BeatRandomSelectionData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatData.PersistOutputs: true in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IBeatRandomSelectionData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// SortedWeights: 'WeightPair[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IWeightPair> SortedWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weights: 'UInt32[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<uint> Weights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumOutputsToFire: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint NumOutputsToFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
