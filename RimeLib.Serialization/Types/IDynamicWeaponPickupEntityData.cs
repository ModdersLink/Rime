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
	/// DynamicWeaponPickupEntityData, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IDynamicWeaponPickupEntityData :
		IPickupEntityData
	{
		/// <summary>
		/// The type of DynamicWeaponPickupEntityData.WeaponSlots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDynamicWeaponPickupSlotData&gt;: 'DynamicWeaponPickupSlotData[]' from Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;uint&gt;: 'UInt32[]' from NFS12.<br/>
		/// </remarks>
		public union WeaponSlotsUnion(IList<IDynamicWeaponPickupSlotData>, IList<uint>);

		/// <remarks>
		/// WeaponSlots: 'DynamicWeaponPickupSlotData[]' in Casablanca, Contact, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'UInt32[]' in NFS12.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WeaponSlotsUnion WeaponSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepAmmoState: 'Boolean' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: true in NFS12, Venice.<br/>
		/// </remarks>
		new bool KeepAmmoState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
