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
	/// RarityLootBucketModifier, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IRarityLootBucketModifier :
		ILootBucketModifierBase
	{
		/// <remarks>
		/// Factor_DCAM_ID_F19_GROUP_11MAN_PRE_MATCH_TEAM_PHOTO_HOME_W_GK_RUN_TO_NET_MIRROR_001_CAMA: 'WeightedLootRarityRange' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Entries: null, WeightedLootRarityRangeAggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		IWeightedLootRarityRange Factor_DCAM_ID_F19_GROUP_11MAN_PRE_MATCH_TEAM_PHOTO_HOME_W_GK_RUN_TO_NET_MIRROR_001_CAMA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RarityLootBucketModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt RarityLootBucketModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
