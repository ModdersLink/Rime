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
	/// ProgressionVehicleUnlockedItemDataProviderEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IProgressionVehicleUnlockedItemDataProviderEntityData :
		IItemDataProviderEntityData
	{
		/// <remarks>
		/// ItemFilters: 'ProgressionVehicleItemFilters' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Filters: null, ChosenFilter: 0 } in Excalibur.<br/>
		/// </remarks>
		IProgressionVehicleItemFilters ItemFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFiltering: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool UseFiltering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
