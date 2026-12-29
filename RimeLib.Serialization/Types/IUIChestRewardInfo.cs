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
	/// UIChestRewardInfo, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IUIChestRewardInfo :
		IDataContainer
	{
		/// <remarks>
		/// Reward: 'UIChestRewardItem' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { CardPackTextureId: "", ItemName: "", ItemDesc: "", ItemImage: "", ItemCategory: "", ItemNumber: "", ItemClassName: "", ItemCostumeName: "", Rareness: 0, Quantity: 1, ItemType: 0, TeamId: 0, CharacterBlueprint: "", ClassIndex: 0, CostumeIndex: 0, StickerBookClassIndex: 0, StickerBookCostumeIndex: 0, IsCard: true, IsPuzzlePiece: false, IsSpecialConsumable: false, AllSiblingsUnlocked: false, IsPlants: false } in PVZGW2.<br/>
		/// </remarks>
		IUIChestRewardItem Reward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
