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
	/// DealDamageEntityParameters, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IDealDamageEntityParameters
	{
		/// <summary>
		/// The type of DealDamageEntityParameters.UnlockAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUnlockAssetBase?: 'UnlockAssetBase' from Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union UnlockAssetUnion(IUnlockAssetBase?, IUnlockAsset?);

		/// <remarks>
		/// ImpulseMagnitude: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ImpulseMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionWeaponType: 'AntHitReactionWeaponType' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		AntHitReactionWeaponType HitReactionWeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Packed: 0 } in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAsset: 'UnlockAssetBase' in Casablanca, Incom, Tunguska, Walrus, Whiteshark, 'UnlockAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		UnlockAssetUnion UnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DealBulletDamage: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool DealBulletDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5c548a47: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x5c548a47
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePerTeamDamageMultipliers: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool UsePerTeamDamageMultipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyArmorDamage: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool ApplyArmorDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMaterialDamageCalculation: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool UseMaterialDamageCalculation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
