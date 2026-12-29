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
	/// AnimationSignificanceSetup, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAnimationSignificanceSetup
	{
		/// <summary>
		/// The type of AnimationSignificanceSetup.PrioritizationChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachinePublicBoolChannelData?&gt;: 'MotionMachinePublicBoolChannelData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStatePublicBoolChannelData?&gt;: 'CharacterStatePublicBoolChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union PrioritizationChannelsUnion(IList<IMotionMachinePublicBoolChannelData?>, IList<ICharacterStatePublicBoolChannelData?>);

		/// <remarks>
		/// PrioritizationChannels: 'MotionMachinePublicBoolChannelData[]' in Glacier, 'CharacterStatePublicBoolChannelData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		PrioritizationChannelsUnion PrioritizationChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceThresholds: 'Float32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<float> DistanceThresholds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CostData: 'SignificanceCostInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_4_Cost: 100, Significance_1_Cost: 100, Significance_2_Cost: 100 } in Glacier, { Significance_4_Cost: 100, Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_1_Cost: 100, Significance_2_Cost: 100 } in Kingston.<br/>
		/// </remarks>
		ISignificanceCostInfo CostData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
