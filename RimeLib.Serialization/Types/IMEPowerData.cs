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
	/// MEPowerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ItemData.ItemType: 0 in Contact.<br/>
	/// Default of ItemData.CountsOnInventorySpace: false in Contact.<br/>
	/// Default of ItemData.CanPlayerSell: false in Contact.<br/>
	/// Default of ItemData.CanPlayerBuy: false in Contact.<br/>
	/// Default of ItemData.IsItemUnique: true in Contact.<br/>
	/// Default of ItemData.HideInInventory: true in Contact.<br/>
	/// </remarks>
	public interface IMEPowerData :
		IMEEquipmentItemData
	{
		/// <remarks>
		/// ContentData: 'OptionalContentData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { BundleRef: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false }, InstallGroupName: "", DLCInstallPackageName: "" } in Contact.<br/>
		/// </remarks>
		IOptionalContentData ContentData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string PowerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerId: 'MEPowerTag' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEPowerTag? PowerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerType: 'MEPowerType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 3 in Contact.<br/>
		/// </remarks>
		MEPowerType PowerType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerUpgrades: 'MEPowerUpgradeTier[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEPowerUpgradeTier> PowerUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HUDTextureID: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string HUDTextureID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownTimeProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? CooldownTimeProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourceLimitProvider: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? ResourceLimitProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandardResourceCostProvider: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? StandardResourceCostProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourcesPerMineral: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ResourcesPerMineral
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHeldPower: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? IsHeldPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandardChargeCost: 'UInt16' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		ushort StandardChargeCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountsAsMelee: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CountsAsMelee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChargeLimit: 'UInt8' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		byte ChargeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
