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
	/// WeightedRollLeafRow, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IWeightedRollLeafRow :
		IDataContainer
	{
		/// <remarks>
		/// Child: 'HierarchySelectionLeafAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IHierarchySelectionLeafAsset? Child
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TagCondition: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? TagCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
