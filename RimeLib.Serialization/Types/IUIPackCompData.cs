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
	/// UIPackCompData, declared in Havana, PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IUIPackCompData :
		IUIComponentData
	{
		/// <remarks>
		/// AllCategoryDesc: 'InventoryCategory' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { CategoryName: "", ConnectedCategories: null, CategoryEmptyName: "", CategoryDescription: "" } in Havana.<br/>
		/// </remarks>
		IInventoryCategory AllCategoryDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryNamesList: 'InventoryCategory[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IInventoryCategory> CategoryNamesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
