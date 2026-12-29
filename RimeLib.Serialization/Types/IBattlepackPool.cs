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
	/// BattlepackPool, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IBattlepackPool :
		IAsset
	{
		/// <summary>
		/// The type of BattlepackPool.BattlepackItems, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IUnlockAssetBase?&gt;: 'UnlockAssetBase[]' from Havana, Tunguska, Warsaw.<br/>
		/// IList&lt;IBattlepackWeightedUnlockItem&gt;: 'BattlepackWeightedUnlockItem[]' from PVZGW1.<br/>
		/// </remarks>
		public union BattlepackItemsUnion(IList<IUnlockAssetBase?>, IList<IBattlepackWeightedUnlockItem>);

		/// <summary>
		/// The type of BattlepackPool.Boosts, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBattlepackWeightedBoostItem&gt;: 'BattlepackWeightedBoostItem[]' from PVZGW1.<br/>
		/// IList&lt;IBoostData?&gt;: 'BoostData[]' from Tunguska, Warsaw.<br/>
		/// </remarks>
		public union BoostsUnion(IList<IBattlepackWeightedBoostItem>, IList<IBoostData?>);

		/// <remarks>
		/// Key: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Label: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RarenessLevel: 'RarenessLevel' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0 in Havana, Tunguska, Warsaw, 1000 in PVZGW1.<br/>
		/// </remarks>
		RarenessLevel RarenessLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlepackItemType: 'BattlepackItemType' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		BattlepackItemType BattlepackItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlepackItems: 'UnlockAssetBase[]' in Havana, Tunguska, Warsaw, 'BattlepackWeightedUnlockItem[]' in PVZGW1.<br/>
		/// Flags: none in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		BattlepackItemsUnion BattlepackItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BattlepackConsumables: 'BattlepackPoolConsumableItem[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IBattlepackPoolConsumableItem?> BattlepackConsumables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Boosts: 'BattlepackWeightedBoostItem[]' in PVZGW1, 'BoostData[]' in Tunguska, Warsaw.<br/>
		/// Flags: none in PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		BoostsUnion Boosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackChain: 'BattlepackFallbackChain' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IBattlepackFallbackChain? FallbackChain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
