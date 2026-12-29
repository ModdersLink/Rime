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
	/// PersistentCriteriaStatRef, declared in Casablanca, Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IPersistentCriteriaStatRef :
		IAbstractPersistentStatRef
	{
		/// <summary>
		/// The type of PersistentCriteriaStatRef.Criteria, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICriteriaData?: 'CriteriaData' from Casablanca, Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CriteriaUnion(ICriteriaData?, IDataContainer?);

		/// <summary>
		/// The type of PersistentCriteriaStatRef.ParamX, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryData?: 'StatCategoryData' from Casablanca.<br/>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ParamXUnion(IStatCategoryData?, IStatsCategoryBaseData?, IDataContainer?);

		/// <summary>
		/// The type of PersistentCriteriaStatRef.ParamY, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryData?: 'StatCategoryData' from Casablanca.<br/>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ParamYUnion(IStatCategoryData?, IStatsCategoryBaseData?, IDataContainer?);

		/// <summary>
		/// The type of PersistentCriteriaStatRef.CriteriaOwner, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAwardData?: 'AwardData' from Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CriteriaOwnerUnion(IAwardData?, IDataContainer?);

		/// <remarks>
		/// Criteria: 'CriteriaData' in Casablanca, Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CriteriaUnion Criteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamX: 'StatCategoryData' in Casablanca, 'StatsCategoryBaseData' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ParamXUnion ParamX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamY: 'StatCategoryData' in Casablanca, 'StatsCategoryBaseData' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ParamYUnion ParamY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriteriaOwner: 'AwardData' in Casablanca, Contact, DAI, Havana, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CriteriaOwnerUnion CriteriaOwner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
