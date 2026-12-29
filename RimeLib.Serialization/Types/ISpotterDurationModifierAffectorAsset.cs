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
	/// SpotterDurationModifierAffectorAsset, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISpotterDurationModifierAffectorAsset :
		IAffectorAsset
	{
		/// <summary>
		/// The type of SpotterDurationModifierAffectorAsset.RankData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISpotterDurationModifierAffectorData&gt;: 'SpotterDurationModifierAffectorData[]' from Casablanca.<br/>
		/// IList&lt;ISpottingDurationModifierAffectorData&gt;: 'SpottingDurationModifierAffectorData[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union RankDataUnion(IList<ISpotterDurationModifierAffectorData>, IList<ISpottingDurationModifierAffectorData>);

		/// <remarks>
		/// RankData: 'SpotterDurationModifierAffectorData[]' in Casablanca, 'SpottingDurationModifierAffectorData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		RankDataUnion RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpotterDurationModifierAffectorAssetAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt SpotterDurationModifierAffectorAssetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
