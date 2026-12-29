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
	/// CriteriaStarCategoryData, declared in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ICriteriaStarCategoryData :
		IDataContainer
	{
		/// <remarks>
		/// CriteriaInstances: 'CriteriaStarCategoryInstance[]' in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Contact, DAI, Havana, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<ICriteriaStarCategoryInstance> CriteriaInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
