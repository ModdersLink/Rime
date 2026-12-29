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
	/// GeneratedItemData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IGeneratedItemData :
		IRaceItemData
	{
		/// <remarks>
		/// PerformanceItemToGenerate: 'PerformanceModificationItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IPerformanceModificationItemData? PerformanceItemToGenerate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtremityDistribution: 'NormalDistribution' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UpperBound: 0.0, StandardDeviation: 0.0, LowerBound: 0.0, Mean: 0.0 } in Roboto.<br/>
		/// </remarks>
		INormalDistribution ExtremityDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceDistribution: 'NormalDistribution' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UpperBound: 0.0, StandardDeviation: 0.0, LowerBound: 0.0, Mean: 0.0 } in Roboto.<br/>
		/// </remarks>
		INormalDistribution PerformanceDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropWeight: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.0 in Roboto.<br/>
		/// </remarks>
		float DropWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
