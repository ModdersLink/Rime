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
	/// NFSCustomizationItemTagSorterEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSCustomizationItemTagSorterEntityData :
		INFSRaceItemSorterBaseEntityData
	{
		/// <remarks>
		/// SortingTags: 'NFSItemTags[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<INFSItemTags> SortingTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortToFront: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool SortToFront
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
