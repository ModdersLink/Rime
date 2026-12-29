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
	/// PerkSystemAsset, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPerkSystemAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MaxPerkSlots: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 5 in PVZGW3.<br/>
		/// </remarks>
		uint MaxPerkSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedCharacterPerks: 'PerkAsset[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IPerkAsset?> SharedCharacterPerks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedClassCategorizationPerks: 'CategorizedPerk[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ICategorizedPerk> SharedClassCategorizationPerks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerkSlotSaveIdPrefix: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "PERKSLOT_" in PVZGW3.<br/>
		/// </remarks>
		string PerkSlotSaveIdPrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailablePerkPoints: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 7 in PVZGW3.<br/>
		/// </remarks>
		uint AvailablePerkPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
