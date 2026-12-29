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
	/// LootBucket, declared in Casablanca, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier.<br/>
	/// </remarks>
	public interface ILootBucket :
		ILootBase,
		IPackedEnumerationValue
	{
		/// <remarks>
		/// Loot: 'LootWithWeight[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ILootWithWeight?> Loot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseChance: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 100 in Glacier.<br/>
		/// </remarks>
		uint BaseChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// Entries: 'LootBucketItemEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILootBucketItemEntry?> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x932f3069: 'DiceExpressionGraphBase' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceExpressionGraphBase? _field_0x932f3069
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootBucketModifiers: '_type_0x0c0d6c3c[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0x0c0d6c3c?> LootBucketModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootBucketAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt LootBucketAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
