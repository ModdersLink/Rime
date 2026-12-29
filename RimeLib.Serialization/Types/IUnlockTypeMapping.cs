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
	/// UnlockTypeMapping, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IUnlockTypeMapping
	{
		/// <remarks>
		/// CategoryData: 'UnlockCategoryData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { CategorySID: null, DisplayAssetOverride: { VehicleId: 0, MeshId: 0, EquipmentId: 0, CharacterId: 0 }, CustomizationSubType: 0, CelebrationTier: 4 } in Glacier.<br/>
		/// </remarks>
		IUnlockCategoryData CategoryData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockType: 'UIUnlockItemType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		UIUnlockItemType UnlockType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockTypeSid: 'LocalizedStringId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ILocalizedStringId? UnlockTypeSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
