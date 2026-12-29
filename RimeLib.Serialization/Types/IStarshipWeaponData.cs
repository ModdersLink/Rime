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
	/// StarshipWeaponData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipWeaponData :
		IGameDataContainer
	{
		/// <remarks>
		/// SoundConfiguration: 'StarshipWeaponSoundConfiguration' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipWeaponSoundConfiguration? SoundConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightSetupOnFire: 'WeaponLightSetupData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IWeaponLightSetupData? LightSetupOnFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebuffEffect: 'DebuffWeaponEffect' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IDebuffWeaponEffect? DebuffEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileList: 'StarshipProjectileParameters[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipProjectileParameters> ProjectileList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveAttributeModifiers: 'StarshipAttributeModifiersConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipAttributeModifiersConfig? PassiveAttributeModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttributeModifier: 'IncomAttributeModifier[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IIncomAttributeModifier?> AttributeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowDeployedMissileInfoPostDestructionTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float ShowDeployedMissileInfoPostDestructionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDeployedMissileOutputData: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool EnableDeployedMissileOutputData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAttributeModifiersInPreFire: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ApplyAttributeModifiersInPreFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAttributeModifiersInCharge: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ApplyAttributeModifiersInCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
