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
	/// SoldierCharacterItem, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISoldierCharacterItem
	{
		/// <summary>
		/// The type of SoldierCharacterItem.Character, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterDefinition?: 'CharacterDefinition' from Casablanca.<br/>
		/// IMeshDefinition?: 'MeshDefinition' from Glacier, Kingston.<br/>
		/// </remarks>
		public union CharacterUnion(ICharacterDefinition?, IMeshDefinition?);

		/// <remarks>
		/// Character: 'CharacterDefinition' in Casablanca, 'MeshDefinition' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		CharacterUnion Character
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slots: 'SoldierCharacterItemSlot[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISoldierCharacterItemSlot> Slots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
