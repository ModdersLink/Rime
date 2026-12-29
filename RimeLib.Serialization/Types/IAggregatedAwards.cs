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
	/// AggregatedAwards, declared in Casablanca, Glacier, Kingston, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, PVZGW3.<br/>
	/// </remarks>
	public interface IAggregatedAwards :
		IAsset
	{
		/// <summary>
		/// The type of AggregatedAwards.RuntimeAwards, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IAssetReference&gt;: 'AssetReference[]' from Casablanca.<br/>
		/// IList&lt;IAwardData?&gt;: 'AwardData[]' from Glacier.<br/>
		/// </remarks>
		public union RuntimeAwardsUnion(IList<IAssetReference>, IList<IAwardData?>);

		/// <remarks>
		/// RuntimeAwards: 'AssetReference[]' in Casablanca, 'AwardData[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier.<br/>
		/// </remarks>
		RuntimeAwardsUnion RuntimeAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeAchievements: 'AssetReference[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IAssetReference> RuntimeAchievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardDataTrees: 'AwardDataTree[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IAwardDataTree?> AwardDataTrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
