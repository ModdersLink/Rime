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
	/// CharacterKitAppearanceIdCollection, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ICharacterKitAppearanceIdCollection :
		IDataContainer
	{
		/// <remarks>
		/// CharacterKitAppearances: 'CharacterKitAppearanceIdData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<ICharacterKitAppearanceIdData?> CharacterKitAppearances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
