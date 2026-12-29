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
	/// EadpStats, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IEadpStats :
		IAsset,
		IEadpStatCategories
	{
		/// <remarks>
		/// StatCategories: 'EadpStatCategoryData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		new IList<IEadpStatCategoryData?> StatCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BFPersistenceData: 'PersistenceData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IPersistenceData? BFPersistenceData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
