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
	/// AwardableTreeBase, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAwardableTreeBase :
		ITreeBase,
		IDiceTreeBase
	{
		/// <summary>
		/// The type of AwardableTreeBase.StatCategoryTreeCollection, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryTreeCollection?: 'StatCategoryTreeCollection' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union StatCategoryTreeCollectionUnion(IStatCategoryTreeCollection?, IDataContainer?);

		/// <summary>
		/// The type of AwardableTreeBase.GeneralCriteria, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICriteriaData?&gt;: 'CriteriaData[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IStatCriteriaData?&gt;: 'StatCriteriaData[]' from Incom, Walrus, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union GeneralCriteriaUnion(IList<ICriteriaData?>, IList<IStatCriteriaData?>, IList<IDataContainer?>);

		/// <remarks>
		/// StatCategoryTreeCollection: 'StatCategoryTreeCollection' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		StatCategoryTreeCollectionUnion StatCategoryTreeCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralCriteria: 'CriteriaData[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'StatCriteriaData[]' in Incom, Walrus, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		GeneralCriteriaUnion GeneralCriteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeneralStatistics: 'Boolean' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool GeneralStatistics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
