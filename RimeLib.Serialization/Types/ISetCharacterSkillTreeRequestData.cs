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
	/// SetCharacterSkillTreeRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ISetCharacterSkillTreeRequestData
	{
		/// <remarks>
		/// parameters: 'SetCharacterSkillTreeQueryParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { characterId: "" } in Contact.<br/>
		/// </remarks>
		ISetCharacterSkillTreeQueryParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'CharacterSkillTreeCollectionDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICharacterSkillTreeCollectionDto? payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
