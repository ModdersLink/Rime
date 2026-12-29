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
	/// NFSCustomizationEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSCustomizationEntityData :
		IEntityData
	{
		/// <remarks>
		/// UnequipItem: 'UnequipTemplateItemData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnequipTemplateItemData? UnequipItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Currency: 'CurrencyItemData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ICurrencyItemData? Currency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticFilters: 'NFSCustomizationFilter[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<INFSCustomizationFilter?> StaticFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedBrand: 'NFSBrandInfoData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		INFSBrandInfoData? SelectedBrand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
