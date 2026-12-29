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
	/// CharacterArchetypeSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ICharacterArchetypeSettings :
		ISystemSettings
	{
		/// <remarks>
		/// GlobalCharacterArchetypes: 'CharacterArchetype[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICharacterArchetype> GlobalCharacterArchetypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCharacterArchetype: 'CharacterArchetype' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Id: 0 } in Morrison.<br/>
		/// </remarks>
		ICharacterArchetype DefaultCharacterArchetype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
