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
	/// WeaponPickupEntityData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IWeaponPickupEntityData :
		IPickupEntityData
	{
		/// <remarks>
		/// Weapons: 'WeaponPickupData[]' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		IList<IWeaponPickupData> Weapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseForPersistence: 'Boolean' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: true in NFS12, Venice.<br/>
		/// </remarks>
		bool UseForPersistence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
