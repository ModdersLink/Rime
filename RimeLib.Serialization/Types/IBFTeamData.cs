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
	/// BFTeamData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// Default of TeamData.Faction: 5 in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFTeamData :
		ITeamData
	{
		/// <summary>
		/// The type of BFTeamData.FactionNameSID, which differs between games.
		/// </summary>
		/// <remarks>
		/// string: 'CString' from Casablanca, Tunguska.<br/>
		/// ILocalizedStringId?: 'LocalizedStringId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union FactionNameSIDUnion(string, ILocalizedStringId?);

		/// <summary>
		/// The type of BFTeamData.AbbreviationSID, which differs between games.
		/// </summary>
		/// <remarks>
		/// string: 'CString' from Casablanca, Tunguska.<br/>
		/// ILocalizedStringId?: 'LocalizedStringId' from Glacier, Kingston.<br/>
		/// </remarks>
		public union AbbreviationSIDUnion(string, ILocalizedStringId?);

		/// <remarks>
		/// BFFaction: 'BFFactionId' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 11 in Casablanca, 13 in Tunguska.<br/>
		/// </remarks>
		BFFactionId BFFaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourceName: 'CString' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska, none in Glacier.<br/>
		/// Default: "neutral" in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		string ResourceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FactionNameSID: 'CString' in Casablanca, Tunguska, 'LocalizedStringId' in Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska, none in Glacier, Kingston.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		FactionNameSIDUnion FactionNameSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbbreviationSID: 'CString' in Casablanca, Tunguska, 'LocalizedStringId' in Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska, none in Glacier, Kingston.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		AbbreviationSIDUnion AbbreviationSID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSoldiers: 'VeniceSoldierCustomizationAsset[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IVeniceSoldierCustomizationAsset?> DefaultSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVehicles: 'VeniceVehicleCustomizationAsset[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IVeniceVehicleCustomizationAsset?> DefaultVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSlots: 'VehicleClassAsset[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IVehicleClassAsset?> VehicleSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierSlots: 'SoldierSlot[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<ISoldierSlot?> SoldierSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleOperatorSlots: 'VehicleOperatorSlot[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IVehicleOperatorSlot?> VehicleOperatorSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShareVisualCustomization: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ShareVisualCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AITeamCustomization: 'AITeamCustomizationAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAITeamCustomizationAsset? AITeamCustomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityPickupList: 'AbilityPickupListAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAbilityPickupListAsset? AbilityPickupList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9718e7ec: '_type_0xff4da4d6[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xff4da4d6> _field_0x9718e7ec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FactionNameSIDLegacy: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string FactionNameSIDLegacy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Soldiers: 'SoldierCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoldierCustomizationAsset?> Soldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllUnits: 'CharacterUnitCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICharacterUnitCollection? AllUnits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllVehicleEquipmentpackages: 'EquipmentPackage[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IEquipmentPackage> AllVehicleEquipmentpackages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa349bd4e: '_type_0xd57616dc[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xd57616dc> _field_0xa349bd4e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamCustomizationRuntimeLookupData: 'TeamCustomizationRuntimeLookupData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ITeamCustomizationRuntimeLookupData? TeamCustomizationRuntimeLookupData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbbreviationSIDLegacy: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string AbbreviationSIDLegacy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FactionImage: 'SvgImage' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ISvgImage? FactionImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x96fe44c4: '_type_0xd57616dc[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xd57616dc> _field_0x96fe44c4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttributeIsRandom: '_type_0xd57616dc[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<I_type_0xd57616dc> AttributeIsRandom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshDefinitionSoldierWeaponAbilityMappings: 'MeshDefinitionSoldierWeaponAbilityMapping[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IMeshDefinitionSoldierWeaponAbilityMapping> MeshDefinitionSoldierWeaponAbilityMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllPlayerAbilities: 'PlayerAbilityCollection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IPlayerAbilityCollection? AllPlayerAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vehicles: 'VehicleCustomizationAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IVehicleCustomizationAsset?> Vehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllSoldierEquipmentPackages: 'EquipmentPackage[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IEquipmentPackage> AllSoldierEquipmentPackages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1afb3530: 'PlayerAbilityCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IPlayerAbilityCollection? _field_0x1afb3530
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x94b3f607: '_type_0x682c44e2' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x682c44e2? _field_0x94b3f607
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterLoadoutSettings: 'CharacterLoadoutSettingsAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterLoadoutSettingsAsset? CharacterLoadoutSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierLoadoutSettings: 'SoldierLoadoutSettingsAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ISoldierLoadoutSettingsAsset? SoldierLoadoutSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AISoldiers: 'VeniceSoldierCustomizationAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IVeniceSoldierCustomizationAsset?> AISoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdf179615: 'PlayerAbilityCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IPlayerAbilityCollection? _field_0xdf179615
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AISoldiersOverrides: 'AISoldiersOverridesAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IAISoldiersOverridesAsset? AISoldiersOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x571dee50: '_type_0x3fdb9572' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		I_type_0x3fdb9572? _field_0x571dee50
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
