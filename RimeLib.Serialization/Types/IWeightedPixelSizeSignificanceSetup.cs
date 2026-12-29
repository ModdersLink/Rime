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
	/// WeightedPixelSizeSignificanceSetup, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeightedPixelSizeSignificanceSetup
	{
		/// <remarks>
		/// WeightingCurve: 'FloatCurve' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? WeightingCurve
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
