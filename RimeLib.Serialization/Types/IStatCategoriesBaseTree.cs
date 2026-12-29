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
	/// StatCategoriesBaseTree, declared in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStatCategoriesBaseTree :
		ITreeBase
	{
		/// <summary>
		/// The type of StatCategoriesBaseTree.RootBaseCategories, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IStatsCategoryBaseData?&gt;: 'StatsCategoryBaseData[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union RootBaseCategoriesUnion(IList<IStatsCategoryBaseData?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of StatCategoriesBaseTree.ParamX, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICriteriaData?&gt;: 'CriteriaData[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ParamXUnion(IList<ICriteriaData?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of StatCategoriesBaseTree.ParamY, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICriteriaData?&gt;: 'CriteriaData[]' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ParamYUnion(IList<ICriteriaData?>, IList<IDataContainer?>);

		/// <remarks>
		/// RootBaseCategories: 'StatsCategoryBaseData[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		RootBaseCategoriesUnion RootBaseCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamX: 'CriteriaData[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ParamXUnion ParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamY: 'CriteriaData[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ParamYUnion ParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessAllLevelsInTree: 'Boolean' in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool ProcessAllLevelsInTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
