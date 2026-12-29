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
	/// TwoWayFeatureMorphOption, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITwoWayFeatureMorphOption :
		IBWHeadCustomizationOption
	{
		/// <remarks>
		/// PositiveFeature: 'FeatureMorphDescription' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Maximum: 1.0, NameHash: 0 } in Morrison.<br/>
		/// </remarks>
		IFeatureMorphDescription PositiveFeature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NegativeFeature: 'FeatureMorphDescription' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Maximum: 1.0, NameHash: 0 } in Morrison.<br/>
		/// </remarks>
		IFeatureMorphDescription NegativeFeature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistributionDeviation: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.2 in Morrison.<br/>
		/// </remarks>
		float DistributionDeviation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
