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
	/// IngameMenuCategory, declared in Havana, PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IIngameMenuCategory
	{
		/// <remarks>
		/// CategoryType: 'IngameMenuCategoryType' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IngameMenuCategoryType CategoryType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Elements: 'IngameMenuElementData[]' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IIngameMenuElementData> Elements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
