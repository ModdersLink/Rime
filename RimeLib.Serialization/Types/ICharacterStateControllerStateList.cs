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
	/// CharacterStateControllerStateList, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateControllerStateList
	{
		/// <remarks>
		/// SlotList: 'CharacterStateControllerStateSlotList' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { OwnerData: 0, IsReplication: false, GameStateTable: null } in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStateControllerStateSlotList SlotList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
