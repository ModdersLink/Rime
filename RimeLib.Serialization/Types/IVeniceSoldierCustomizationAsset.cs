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
	/// VeniceSoldierCustomizationAsset, declared in Casablanca, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IVeniceSoldierCustomizationAsset :
		ISoldierCustomizationAsset
	{
		/// <remarks>
		/// Archetype: 'SoldierArchetypeAsset' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ISoldierArchetypeAsset? Archetype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'PlayerKitCategory' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		PlayerKitCategory Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitId: 'CString' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		string KitId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIKitIconId: 'CString' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "kit.unknown" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		string UIKitIconId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShortName: 'CString' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		string ShortName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LongName: 'CString' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		string LongName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryRole: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string PrimaryRole
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryRole: 'CString' in Casablanca, Tunguska.<br/>
		/// Flags: LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: "" in Casablanca, Tunguska.<br/>
		/// </remarks>
		string SecondaryRole
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassSpecializationTable: 'CustomizationTable' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		ICustomizationTable? ClassSpecializationTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Affectors: 'SoldierAffectorCustomization[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ISoldierAffectorCustomization> Affectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectorList: 'SoldierAffectorCustomizationListAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ISoldierAffectorCustomizationListAsset? AffectorList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCharacterIndex: 'UInt32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		uint DefaultCharacterIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterList: 'SoldierCustomizationCharacterListAsset' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ISoldierCustomizationCharacterListAsset? CharacterList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalWeaponUnlocks: 'UnlockAssetBase[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> AdditionalWeaponUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PVEUnlocks: 'UnlockAssetBase[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> PVEUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KitType: 'KitType' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 5 in Havana.<br/>
		/// </remarks>
		KitType KitType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutUnlocks: 'UnlockAssetBase[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> LoadoutUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatsCategory: 'StatsCategoryBaseData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IStatsCategoryBaseData? StatsCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierCustomizationItemHash: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint SoldierCustomizationItemHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelUnlockGate: 'StatsCategoryLevelData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IStatsCategoryLevelData? LevelUnlockGate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationModifiers: 'CustomizationModifiers' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICustomizationModifiers? CustomizationModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gameplay: 'SoldierCustomizationGameplayAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ISoldierCustomizationGameplayAsset? Gameplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationTags: 'CategorizationTagCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		new ICategorizationTagCollection? CategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		new uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldIconIdentifier: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint WorldIconIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa6b275e6: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0xa6b275e6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6549ecec: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x6549ecec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPKitType: 'MPKitType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		MPKitType MPKitType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoSpotOnADS: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AutoSpotOnADS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamesComUnits: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> GamesComUnits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
