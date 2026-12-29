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
	/// SafeHouseAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ISafeHouseAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// OwnedUnlock: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? OwnedUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SafeHouseName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "Safehouse" in Excalibur.<br/>
		/// </remarks>
		string SafeHouseName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchasableUnlock: 'UnlockAssetBase' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IUnlockAssetBase? PurchasableUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchasePrice: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint PurchasePrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGarage: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsGarage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
