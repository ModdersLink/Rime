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
	/// EmoteEventEntityData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IEmoteEventEntityData :
		IEntityData
	{
		/// <remarks>
		/// TeamId: 'TeamId' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterIdData: 'CharacterIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ICharacterIdData? CharacterIdData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmoteIdData: 'EmoteIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IEmoteIdData? EmoteIdData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityIdData: 'AbilityIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IAbilityIdData? AbilityIdData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Events: 'EmoteEventInfo[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IEmoteEventInfo> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		int Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
