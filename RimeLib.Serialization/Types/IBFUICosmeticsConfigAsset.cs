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
	/// BFUICosmeticsConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUICosmeticsConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// WeaponConfig: 'BFUIWeaponCosmeticsConfig' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { NoStickerItem: { SvgImage: null, NameSid: null, Image: null }, NoCamoItem: { SvgImage: null, NameSid: null, Image: null }, NoPartLookItem: { SvgImage: null, NameSid: null, Image: null }, _field_0x4562df2b: { SvgImage: null, NameSid: null, Image: null }, NoCharmItem: { SvgImage: null, NameSid: null, Image: null }, WeaponSkinTabs: null, CharmTabs: null, _field_0x63a216f9: null, CamoTabs: null, PartLookTabs: null, StickerTabs: null, CamoSlotId: 0, WeaponSkinSlotId: 0, CharmSlotId: 0, _field_0x3ae7d70a: 0, _field_0x7b76bdbe: 0 } in Glacier, { NoCharmItem: { NameSid: null, Image: null }, CharmSlotId: 0 } in Kingston.<br/>
		/// </remarks>
		IBFUIWeaponCosmeticsConfig WeaponConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleConfig: 'BFUIVehicleCosmeticsConfig' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { NoDecalItem: { SvgImage: null, NameSid: null, Image: null }, DecalTabs: null, SkinTabs: null, SkinSlotId: 0, DecalSlotId: 0 } in Glacier, { NoDecalItem: { NameSid: null, Image: null }, DecalSlotId: 0 } in Kingston.<br/>
		/// </remarks>
		IBFUIVehicleCosmeticsConfig VehicleConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscConfig: 'BFUIMiscCosmeticsConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { NoPatchItem: { SvgImage: null, NameSid: null, Image: null }, ParachuteTabs: null, PatchTabs: null } in Glacier.<br/>
		/// </remarks>
		IBFUIMiscCosmeticsConfig MiscConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommoRoseConfig: 'BFUICommoroseCosmeticsConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SlotDefaultItem: { SvgImage: null, NameSid: null, Image: null }, Categories: null } in Glacier.<br/>
		/// </remarks>
		IBFUICommoroseCosmeticsConfig CommoRoseConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterConfig: 'BFUICharacterCosmeticsConfig' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { SkinTabs: null, TakedownMeleeAbilityCategoryId: 0, BodySlotId: 0, HeadSlotId: 0 } in Glacier, { TakedownMeleeAbilityCategoryId: 0, BodySlotId: 0, HeadSlotId: 0 } in Kingston.<br/>
		/// </remarks>
		IBFUICharacterCosmeticsConfig CharacterConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf100153f: 'LocalizedStringId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILocalizedStringId? _field_0xf100153f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
