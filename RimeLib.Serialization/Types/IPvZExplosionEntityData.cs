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
	/// PvZExplosionEntityData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPvZExplosionEntityData :
		IExplosionEntityData
	{
		/// <summary>
		/// The type of PvZExplosionEntityData.WeaponAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPVZCharacterWeaponUnlockAsset?: 'PVZCharacterWeaponUnlockAsset' from PVZGW2.<br/>
		/// IPVZCharacterWeaponAsset?: 'PVZCharacterWeaponAsset' from PVZGW3.<br/>
		/// </remarks>
		public union WeaponAssetUnion(IPVZCharacterWeaponUnlockAsset?, IPVZCharacterWeaponAsset?);

		/// <remarks>
		/// AllowMultiDetonate: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool AllowMultiDetonate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyDamageOnSameTeamOnly: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ApplyDamageOnSameTeamOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAsset: 'PVZCharacterWeaponUnlockAsset' in PVZGW2, 'PVZCharacterWeaponAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		WeaponAssetUnion WeaponAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeIncomingPlayerEvent: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ExcludeIncomingPlayerEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
