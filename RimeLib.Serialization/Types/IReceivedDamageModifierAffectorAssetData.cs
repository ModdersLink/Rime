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
	/// ReceivedDamageModifierAffectorAssetData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IReceivedDamageModifierAffectorAssetData
	{
		/// <summary>
		/// The type of ReceivedDamageModifierAffectorAssetData.DamageMultiplier, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca, Kingston.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// </remarks>
		public union DamageMultiplierUnion(float, ITweakableFloat);

		/// <summary>
		/// The type of ReceivedDamageModifierAffectorAssetData.ApplyToExplosionDamage, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Casablanca, Kingston.<br/>
		/// ITweakableBool: 'TweakableBool' from Glacier.<br/>
		/// </remarks>
		public union ApplyToExplosionDamageUnion(bool, ITweakableBool);

		/// <summary>
		/// The type of ReceivedDamageModifierAffectorAssetData.ApplyToBulletDamage, which differs between games.
		/// </summary>
		/// <remarks>
		/// bool: 'Boolean' from Casablanca, Kingston.<br/>
		/// ITweakableBool: 'TweakableBool' from Glacier.<br/>
		/// </remarks>
		public union ApplyToBulletDamageUnion(bool, ITweakableBool);

		/// <summary>
		/// The type of ReceivedDamageModifierAffectorAssetData.ApplyToHealing, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITweakableBool: 'TweakableBool' from Glacier.<br/>
		/// bool: 'Boolean' from Kingston.<br/>
		/// </remarks>
		public union ApplyToHealingUnion(ITweakableBool, bool);

		/// <remarks>
		/// DamageMultiplier: 'Float32' in Casablanca, Kingston, 'TweakableFloat' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Kingston, { SettingReference: { Item: null }, FallbackValue: 1.0 } in Glacier.<br/>
		/// </remarks>
		DamageMultiplierUnion DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyToExplosionDamage: 'Boolean' in Casablanca, Kingston, 'TweakableBool' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: true in Casablanca, Kingston, { SettingReference: { Item: null }, FallbackValue: true } in Glacier.<br/>
		/// </remarks>
		ApplyToExplosionDamageUnion ApplyToExplosionDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyToBulletDamage: 'Boolean' in Casablanca, Kingston, 'TweakableBool' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: true in Casablanca, Kingston, { SettingReference: { Item: null }, FallbackValue: true } in Glacier.<br/>
		/// </remarks>
		ApplyToBulletDamageUnion ApplyToBulletDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyToHealing: 'TweakableBool' in Glacier, 'Boolean' in Kingston.<br/>
		/// Flags: none in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier, false in Kingston.<br/>
		/// </remarks>
		ApplyToHealingUnion ApplyToHealing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
