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
	/// WeaponPickupData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IWeaponPickupData
	{
		/// <summary>
		/// The type of WeaponPickupData.Weapon, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISoldierWeaponBlueprint?: 'SoldierWeaponBlueprint' from NFS12, Venice.<br/>
		/// </remarks>
		public union WeaponUnion(IDataContainer?, ISoldierWeaponBlueprint?);

		/// <remarks>
		/// Weapon: 'DataContainer' in MOHW, 'SoldierWeaponBlueprint' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		WeaponUnion Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSlot: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint WeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltWeaponSlot: 'Int32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: -1 in NFS12, Venice.<br/>
		/// </remarks>
		int AltWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedToWeaponSlot: 'Int32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: -1 in NFS12, Venice.<br/>
		/// </remarks>
		int LinkedToWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinAmmo: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint MinAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAmmo: 'UInt32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in NFS12, Venice.<br/>
		/// </remarks>
		uint MaxAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
