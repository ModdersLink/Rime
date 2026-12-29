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
	/// LootDropObject, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ILootDropObject :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of LootDropObject.DroppedItems, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBaseLootDropEntryRef?&gt;: 'BaseLootDropEntryRef[]' from Contact.<br/>
		/// IList&lt;ILootDropItem?&gt;: 'LootDropItem[]' from DAI.<br/>
		/// </remarks>
		public union DroppedItemsUnion(IList<IBaseLootDropEntryRef?>, IList<ILootDropItem?>);

		/// <remarks>
		/// AssetHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint AssetHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DroppedItems: 'BaseLootDropEntryRef[]' in Contact, 'LootDropItem[]' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		DroppedItemsUnion DroppedItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoldProbability: 'LootGoldProbability' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		LootGoldProbability GoldProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoldQuantity: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int GoldQuantity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
