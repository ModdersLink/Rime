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
	/// StatCategoryTreeCollection, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IStatCategoryTreeCollection :
		IAsset
	{
		/// <summary>
		/// The type of StatCategoryTreeCollection.CategoryTrees, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IStatCategoryTree?&gt;: 'StatCategoryTree[]' from Casablanca, Glacier, Kingston.<br/>
		/// IList&lt;IStatCategoriesBaseTree?&gt;: 'StatCategoriesBaseTree[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IStatsCategoriesBaseTree?&gt;: 'StatsCategoriesBaseTree[]' from Incom, Walrus, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union CategoryTreesUnion(IList<IStatCategoryTree?>, IList<IStatCategoriesBaseTree?>, IList<IStatsCategoriesBaseTree?>, IList<IDataContainer?>);

		/// <remarks>
		/// CategoryTrees: 'StatCategoryTree[]' in Casablanca, Glacier, Kingston, 'StatCategoriesBaseTree[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'StatsCategoriesBaseTree[]' in Incom, Walrus, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CategoryTreesUnion CategoryTrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'StatCategoryData[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IStatCategoryData?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralStatistics: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool GeneralStatistics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralStatisticsCriterias: 'StatCriteriaData[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IStatCriteriaData?> GeneralStatisticsCriterias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
