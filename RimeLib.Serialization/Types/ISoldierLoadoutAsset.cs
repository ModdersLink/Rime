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
	/// SoldierLoadoutAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISoldierLoadoutAsset :
		ICustomizationAsset
	{
		/// <remarks>
		/// IsKillSwitched: 'TweakableBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier.<br/>
		/// </remarks>
		ITweakableBool IsKillSwitched
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllFieldUpgrades: 'FieldUpgradeCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFieldUpgradeCustomizationAsset?> AllFieldUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFieldUpgrades: 'FieldUpgradeCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFieldUpgradeCustomizationAsset?> DefaultFieldUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IUnlockAsset? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllfieldUpgradePaths: 'fieldUpgradePathCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IfieldUpgradePathCustomizationAsset?> AllfieldUpgradePaths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa510d9e2: 'LoadoutSlotId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILoadoutSlotId> _field_0xa510d9e2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFieldUpgradePath: 'fieldUpgradePathCustomizationAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IfieldUpgradePathCustomizationAsset? DefaultFieldUpgradePath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldUpgrades: 'FieldUpgradeCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IFieldUpgradeCustomizationAsset?> FieldUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquipmentSlots: 'EquipmentSlotAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IEquipmentSlotAsset?> EquipmentSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// fieldUpgradePaths: 'fieldUpgradePathCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IfieldUpgradePathCustomizationAsset?> fieldUpgradePaths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
