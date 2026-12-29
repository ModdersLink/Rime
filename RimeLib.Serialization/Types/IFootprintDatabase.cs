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
	/// FootprintDatabase, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IFootprintDatabase :
		IFootprintTreeBase
	{
		/// <summary>
		/// The type of FootprintDatabase.CategoryGroups, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IFootprintCategoryGroup?&gt;: 'FootprintCategoryGroup[]' from Glacier.<br/>
		/// IList&lt;IFootprintSizeGroup?&gt;: 'FootprintSizeGroup[]' from Kingston.<br/>
		/// </remarks>
		public union CategoryGroupsUnion(IList<IFootprintCategoryGroup?>, IList<IFootprintSizeGroup?>);

		/// <remarks>
		/// SizeGroups: 'FootprintSizeGroup[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IFootprintSizeGroup?> SizeGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryGroups: 'FootprintCategoryGroup[]' in Glacier, 'FootprintSizeGroup[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		CategoryGroupsUnion CategoryGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
