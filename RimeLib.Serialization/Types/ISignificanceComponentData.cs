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
	/// SignificanceComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISignificanceComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AnimationSignificanceSetup: 'AnimationSignificanceSetup' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { PrioritizationChannels: null, DistanceThresholds: null, Weight: 1.0, CostData: { Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_4_Cost: 100, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Glacier, { PrioritizationChannels: null, DistanceThresholds: null, Weight: 1.0, CostData: { Significance_4_Cost: 100, Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Kingston.<br/>
		/// </remarks>
		IAnimationSignificanceSetup AnimationSignificanceSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudioSignificanceSetup: 'AudioSignificanceSetup' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { WeightingCurve: null, CostData: { Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_4_Cost: 100, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Glacier.<br/>
		/// </remarks>
		IAudioSignificanceSetup AudioSignificanceSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightedPixelSizeSignificanceSetup: 'WeightedPixelSizeSignificanceSetup' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { WeightingCurve: null, CostData: { Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_4_Cost: 100, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Glacier, { WeightingCurve: null, CostData: { Significance_4_Cost: 100, Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Kingston.<br/>
		/// </remarks>
		IWeightedPixelSizeSignificanceSetup WeightedPixelSizeSignificanceSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightedDistanceSignificanceSetup: 'WeightedDistanceSignificanceSetup' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { WeightingCurve: null, CostData: { Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_4_Cost: 100, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Glacier, { WeightingCurve: null, CostData: { Significance_4_Cost: 100, Significance_3_Cost: 100, Significance_0_Cost: 0, Significance_1_Cost: 100, Significance_2_Cost: 100 } } in Kingston.<br/>
		/// </remarks>
		IWeightedDistanceSignificanceSetup WeightedDistanceSignificanceSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignificanceBindings: 'SignificanceBinding[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISignificanceBinding?> SignificanceBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
