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
	/// StatCategoriesTree, declared in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStatCategoriesTree :
		IStatCategoriesBaseTree
	{
		/// <summary>
		/// The type of StatCategoriesTree.Categories, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IStatsCategoryData?&gt;: 'StatsCategoryData[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union CategoriesUnion(IList<IStatsCategoryData?>, IList<IDataContainer?>);

		/// <remarks>
		/// Categories: 'StatsCategoryData[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CategoriesUnion Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
