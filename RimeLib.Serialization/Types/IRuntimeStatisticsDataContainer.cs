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
	/// RuntimeStatisticsDataContainer, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IRuntimeStatisticsDataContainer :
		IAsset
	{
		/// <remarks>
		/// RuntimeStatistics: 'RuntimeStatisticsData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IRuntimeStatisticsData?> RuntimeStatistics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponStatBlacklist: 'StatCategoryData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IStatCategoryData?> WeaponStatBlacklist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
