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
	/// HealingAffectorData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IHealingAffectorData
	{
		/// <summary>
		/// The type of HealingAffectorData.InitialHeal, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca, Kingston, Walrus.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier.<br/>
		/// </remarks>
		public union InitialHealUnion(float, ITweakableFloat);

		/// <summary>
		/// The type of HealingAffectorData.HealthToRestorePerSecond, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca, Walrus.<br/>
		/// ITweakableFloat: 'TweakableFloat' from Glacier, Kingston.<br/>
		/// </remarks>
		public union HealthToRestorePerSecondUnion(float, ITweakableFloat);

		/// <summary>
		/// The type of HealingAffectorData.Unlock, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUnlockAssetBase?: 'UnlockAssetBase' from Casablanca, Walrus.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union UnlockUnion(IUnlockAssetBase?, IUnlockAsset?);

		/// <remarks>
		/// InitialHeal: 'Float32' in Casablanca, Kingston, Walrus, 'TweakableFloat' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, none in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Walrus, { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier.<br/>
		/// </remarks>
		InitialHealUnion InitialHeal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthToRestorePerSecond: 'Float32' in Casablanca, Walrus, 'TweakableFloat' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus, none in Glacier, Kingston.<br/>
		/// Default: 100.0 in Casablanca, Walrus, { SettingReference: { Item: null }, FallbackValue: 100.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		HealthToRestorePerSecondUnion HealthToRestorePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAssetBase' in Casablanca, Walrus, 'UnlockAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		UnlockUnion Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveOnDamage: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, true in Walrus.<br/>
		/// </remarks>
		bool RemoveOnDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseOnDamage: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float PauseOnDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9a146ebc: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x9a146ebc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PausedHealingBlocksInitialHeal: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool PausedHealingBlocksInitialHeal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
