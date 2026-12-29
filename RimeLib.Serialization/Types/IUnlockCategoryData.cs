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
	/// UnlockCategoryData, declared in Glacier, MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Class in MOHW.<br/>
	/// </remarks>
	public interface IUnlockCategoryData :
		IAsset
	{
		/// <remarks>
		/// CategorySID: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? CategorySID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayAssetOverride: 'BFUIDisplayAssetOverride' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { VehicleId: 0, MeshId: 0, EquipmentId: 0, CharacterId: 0 } in Glacier.<br/>
		/// </remarks>
		IBFUIDisplayAssetOverride DisplayAssetOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationSubType: 'UICustomizationSubType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		UICustomizationSubType CustomizationSubType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CelebrationTier: 'UICelebrationTier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4 in Glacier.<br/>
		/// </remarks>
		UICelebrationTier CelebrationTier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockCategories: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> UnlockCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
