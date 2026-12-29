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
	/// LootConfiguration, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ILootConfiguration :
		IDataContainer
	{
		/// <summary>
		/// The type of LootConfiguration.LootGoldDropRatings, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILootCurrencyQuantityConfig: 'LootCurrencyQuantityConfig' from Contact.<br/>
		/// ILootGoldProbabilityConfig: 'LootGoldProbabilityConfig' from DAI.<br/>
		/// </remarks>
		public union LootGoldDropRatingsUnion(ILootCurrencyQuantityConfig, ILootGoldProbabilityConfig);

		/// <remarks>
		/// LootDropRatings: 'LootItemDropRatingsConfig' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { LootItemProbability_None: 0.0, LootItemProbability_VeryLow: 0.0, LootItemProbability_Low: 0.0, LootItemProbability_Default: 0.0, LootItemProbability_High: 0.0, LootItemProbability_VeryHigh: 0.0, LootItemProbability_Always: 100.0 } in Contact, DAI.<br/>
		/// </remarks>
		ILootItemDropRatingsConfig LootDropRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootGoldDropRatings: 'LootCurrencyQuantityConfig' in Contact, 'LootGoldProbabilityConfig' in DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { LootCurrencyQuantity_None: 0.0, LootCurrencyQuantity_VeryLow: 10.0, LootCurrencyQuantity_Low: 25.0, LootCurrencyQuantity_Medium: 50.0, LootCurrencyQuantity_High: 75.0, LootCurrencyQuantity_VeryHigh: 80.0, LootCurrencyQuantity_Always: 100.0 } in Contact, { LootGoldProbability_None: 0.0, LootGoldProbability_VeryLow: 10.0, LootGoldProbability_Low: 25.0, LootGoldProbability_Medium: 50.0, LootGoldProbability_High: 75.0, LootGoldProbability_VeryHigh: 80.0, LootGoldProbability_Always: 100.0 } in DAI.<br/>
		/// </remarks>
		LootGoldDropRatingsUnion LootGoldDropRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDynamicLootContainers: 'UInt32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 25 in Contact, DAI.<br/>
		/// </remarks>
		uint MaxDynamicLootContainers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootGoldNotificationString: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference LootGoldNotificationString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootItemNotificationString: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference LootItemNotificationString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootSchematicNotificationString: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference LootSchematicNotificationString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootRecipeNotificationString: 'LocalizedStringReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { StringId: 0 } in Contact, DAI.<br/>
		/// </remarks>
		ILocalizedStringReference LootRecipeNotificationString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableLootInteraction: 'PlotFlagReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI.<br/>
		/// </remarks>
		IPlotFlagReference DisableLootInteraction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelDifferenceModifier: 'LevelDifferenceModifier' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Min: 2, Max: 2, MaxDifferenceInLevels: 10 } in Contact.<br/>
		/// </remarks>
		ILevelDifferenceModifier LevelDifferenceModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootGoldDropAmount: 'Delegate_int' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TargetScript: null, arguments: null, DefaultValue: 0 } in DAI.<br/>
		/// </remarks>
		IDelegate_int LootGoldDropAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootResourcesDropAmounts: 'LootResourcesDropAmountsConfig' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PowerResourceQuantity_None: 0, PowerResourceQuantity_VeryLow: 0, PowerResourceQuantity_Low: 0, PowerResourceQuantity_Medium: 0, PowerResourceQuantity_High: 0, PowerResourceQuantity_VeryHigh: 0 } in DAI.<br/>
		/// </remarks>
		ILootResourcesDropAmountsConfig LootResourcesDropAmounts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SigilDLCPackage: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int SigilDLCPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
