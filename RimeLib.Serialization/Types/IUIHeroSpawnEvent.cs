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
	/// UIHeroSpawnEvent, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IUIHeroSpawnEvent :
		IUIGameEvent
	{
		/// <remarks>
		/// PlayerTeamId: 'TeamId' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		TeamId PlayerTeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerName: 'LocalizedString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedString? PlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeroName: 'LocalizedStringId' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedStringId? HeroName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterId: 'CharacterIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ICharacterIdData? CharacterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
