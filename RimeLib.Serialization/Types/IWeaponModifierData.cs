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
	/// WeaponModifierData, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponModifierData
	{
		/// <summary>
		/// The type of WeaponModifierData.Modifiers, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IWeaponModifierBase?&gt;: 'WeaponModifierBase[]' from Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union ModifiersUnion(IList<IWeaponModifierBase?>, IList<IDataContainer?>);

		/// <summary>
		/// The type of WeaponModifierData.UnlockAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IUnlockAssetBase?: 'UnlockAssetBase' from NFS12, Venice.<br/>
		/// </remarks>
		public union UnlockAssetUnion(IDataContainer?, IUnlockAssetBase?);

		/// <remarks>
		/// UnlockAssetGuid: 'Guid' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Guid UnlockAssetGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'WeaponModifierBase[]' in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ModifiersUnion Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAsset: 'DataContainer' in MOHW, 'UnlockAssetBase' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		UnlockAssetUnion UnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdvancedLogic: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? AdvancedLogic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
