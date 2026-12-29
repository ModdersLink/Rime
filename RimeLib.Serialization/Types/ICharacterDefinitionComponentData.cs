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
	/// CharacterDefinitionComponentData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterDefinitionComponentData :
		IGameComponentData,
		IMeshDefinitionComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2 in Casablanca.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterDefinition: 'CharacterDefinition' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICharacterDefinition? CharacterDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
