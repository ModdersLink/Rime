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
	/// SetCharacterAppearanceRequestData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface ISetCharacterAppearanceRequestData
	{
		/// <remarks>
		/// parameters: 'SetCharacterAppearanceRequestParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { characterId: "" } in Contact.<br/>
		/// </remarks>
		ISetCharacterAppearanceRequestParameters parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// payload: 'CharacterAppearanceDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICharacterAppearanceDto? payload
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
