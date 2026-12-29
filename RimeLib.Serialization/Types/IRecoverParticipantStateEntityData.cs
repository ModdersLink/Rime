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
	/// RecoverParticipantStateEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRecoverParticipantStateEntityData :
		IParticipantStateEntityData,
		ISyncedParticipantStateEntityData
	{
		/// <remarks>
		/// BackUpVehicleItem: 'RaceVehicleItemData' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IRaceVehicleItemData? BackUpVehicleItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehiclePersistenceKeyHash: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		uint VehiclePersistenceKeyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackUpVehicleTemplateItem: 'TemplateItemData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ITemplateItemData? BackUpVehicleTemplateItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterItems: 'CharacterItemData[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICharacterItemData?> CharacterItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterRequirements: 'ItemRequirements[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IItemRequirements> CharacterRequirements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredVehicleGameplayTag: 'UniqueTag' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IUniqueTag? RequiredVehicleGameplayTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceKeys: 'ItemEntityPersistenceKeys' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IItemEntityPersistenceKeys? PersistenceKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterPersistenceKeyHash: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		uint CharacterPersistenceKeyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadBasedOnActiveCharacter: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool LoadBasedOnActiveCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
