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
	/// ConsumableData, declared in Havana, PVZGW2, PVZGW3, Tunguska, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW2, PVZGW3, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IConsumableData :
		IAsset,
		IDataContainer
	{
		/// <remarks>
		/// ItemKey: 'CString' in Havana, Tunguska.<br/>
		/// Flags: LayoutImmutable in Havana, Tunguska.<br/>
		/// Default: "" in Havana, Tunguska.<br/>
		/// </remarks>
		string ItemKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SellPrice: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1 in Havana.<br/>
		/// </remarks>
		int SellPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'CString' in PVZGW2, PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: "" in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayPersistingActivationsUntilStatsUpload: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool DelayPersistingActivationsUntilStatsUpload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideConsumableIfNoneOwned: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool HideConsumableIfNoneOwned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// License: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string License
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SellbackQuantity: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		int SellbackQuantity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
