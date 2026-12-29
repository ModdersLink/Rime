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
	/// PatchInventoryParticipantStateEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IPatchInventoryParticipantStateEntityData :
		IParticipantStateEntityData
	{
		/// <remarks>
		/// ItemsToMissingDefaultSubItems: 'ItemToMissingDefaultSubItems[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IItemToMissingDefaultSubItems> ItemsToMissingDefaultSubItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CEPRewardAsset: 'CEPRewardAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ICEPRewardAsset? CEPRewardAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemAwardTypes: 'CollectibleItemAwardType[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICollectibleItemAwardType> ItemAwardTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPurchasableItems: 'ItemData[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IItemData?> DefaultPurchasableItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectionKeys: 'GameplayInfoKeyAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameplayInfoKeyAsset?> CollectionKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
