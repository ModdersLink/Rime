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
	/// HasTargetOfType, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IHasTargetOfType :
		IPVZBTreeBoolProvider
	{
		/// <remarks>
		/// TypeFilter: 'AITypeFilterWrapper' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { Filter: -1 } in PVZGW2.<br/>
		/// </remarks>
		IAITypeFilterWrapper TypeFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesFilter: 'CategorySetFilterData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ICategorySetFilterData? CategoriesFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetType: 'AiTargetBehaviorType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		AiTargetBehaviorType TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTypeData: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int TargetTypeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
