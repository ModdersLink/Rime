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
	/// MPRecipe, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IMPRecipe :
		IMPCardPointer
	{
		/// <remarks>
		/// RecipeType: 'MPServerEnums_Kind' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		MPServerEnums_Kind RecipeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemAsset: 'BaseItemAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseItemAsset? ItemAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecipeAsset: 'BaseItemAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBaseItemAsset? RecipeAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Expression: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string Expression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: 'MPSlot[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPSlot?> Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecipeProperties: 'MPUserProperties' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPUserProperties? RecipeProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemProperties: 'MPUserProperties' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPUserProperties? ItemProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemStats: 'MPStat[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPStat?> ItemStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComputedStats: 'MPComputedStat[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IMPComputedStat?> ComputedStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedInSlots: 'Int32[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<int> AllowedInSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlocksSlots: 'Int32[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<int> BlocksSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeltLootTable: 'MPTablePointer' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPTablePointer? MeltLootTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CraftLootTable: 'MPTablePointer' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPTablePointer? CraftLootTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostCraftLootTable: 'MPTablePointer' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IMPTablePointer? PostCraftLootTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Craftable: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Craftable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unique: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool Unique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
