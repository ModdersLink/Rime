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
	/// AmmunitionAffectorData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAmmunitionAffectorData
	{
		/// <summary>
		/// The type of AmmunitionAffectorData.ExcludeSoldiersUnderwater, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableBool: 'TweakableBool' from Glacier.<br/>
		/// bool: 'Boolean' from Kingston.<br/>
		/// </remarks>
		public union ExcludeSoldiersUnderwaterUnion(ITweakableBool, bool);

		/// <summary>
		/// The type of AmmunitionAffectorData.SetAmmunition, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableInt: 'TweakableInt' from Glacier.<br/>
		/// int: 'Int32' from Kingston.<br/>
		/// </remarks>
		public union SetAmmunitionUnion(ITweakableInt, int);

		/// <summary>
		/// The type of AmmunitionAffectorData.SupplyIncSpeed, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union SupplyIncSpeedUnion(ITweakableFloat, float);

		/// <summary>
		/// The type of AmmunitionAffectorData.ExcludeSuppressedSoldierTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union ExcludeSuppressedSoldierTimeUnion(ITweakableFloat, float);

		/// <summary>
		/// The type of AmmunitionAffectorData.ExcludeDamagedSoldierTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// float: 'Float32' from Kingston.<br/>
		/// </remarks>
		public union ExcludeDamagedSoldierTimeUnion(ITweakableFloat, float);

		/// <summary>
		/// The type of AmmunitionAffectorData.ForceSupplyIndividualBullets, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableBool: 'TweakableBool' from Glacier.<br/>
		/// bool: 'Boolean' from Kingston.<br/>
		/// </remarks>
		public union ForceSupplyIndividualBulletsUnion(ITweakableBool, bool);

		/// <remarks>
		/// ExcludeSoldiersUnderwater: 'TweakableBool' in Glacier, 'Boolean' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: true } in Glacier, true in Kingston.<br/>
		/// </remarks>
		ExcludeSoldiersUnderwaterUnion ExcludeSoldiersUnderwater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x89e9d098: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat _field_0x89e9d098
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa84c817b: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: -1 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt _field_0xa84c817b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetAmmunition: 'TweakableInt' in Glacier, 'Int32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: -1 } in Glacier, -1 in Kingston.<br/>
		/// </remarks>
		SetAmmunitionUnion SetAmmunition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstantRefill: 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		ITweakableFloat InstantRefill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupplyIncSpeed: 'TweakableFloat' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier, 1.0 in Kingston.<br/>
		/// </remarks>
		SupplyIncSpeedUnion SupplyIncSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeSuppressedSoldierTime: 'TweakableFloat' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier, 0.0 in Kingston.<br/>
		/// </remarks>
		ExcludeSuppressedSoldierTimeUnion ExcludeSuppressedSoldierTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RefillCurrentSoldierWeapon: 'TweakableBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier.<br/>
		/// </remarks>
		ITweakableBool RefillCurrentSoldierWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplicitAddAmmunition: 'TweakableInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0 } in Glacier.<br/>
		/// </remarks>
		ITweakableInt ExplicitAddAmmunition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeDamagedSoldierTime: 'TweakableFloat' in Glacier, 'Float32' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier, 0.0 in Kingston.<br/>
		/// </remarks>
		ExcludeDamagedSoldierTimeUnion ExcludeDamagedSoldierTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSupplyIndividualBullets: 'TweakableBool' in Glacier, 'Boolean' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier, false in Kingston.<br/>
		/// </remarks>
		ForceSupplyIndividualBulletsUnion ForceSupplyIndividualBullets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForWeaponSlots: 'WeaponSlot[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<WeaponSlot> ExclusiveForWeaponSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoredWeaponClasses: 'WeaponClassEnum[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<WeaponClassEnum> IgnoredWeaponClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForSharedAmmoType: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt ExclusiveForSharedAmmoType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IUnlockAsset? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForWeaponClasses: 'WeaponClassEnum[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<WeaponClassEnum> ExclusiveForWeaponClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForCategorizationTags: 'PackedEnumerationInt[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IPackedEnumerationInt> ExclusiveForCategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSupplyMethod: 'WeaponSupplyMethod' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		WeaponSupplyMethod WeaponSupplyMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoPoolSupplyMethod: 'AmmoPoolSupplyMethod' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		AmmoPoolSupplyMethod AmmoPoolSupplyMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedUpAutoReplenish: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool SpeedUpAutoReplenish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
