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
	/// CharacterStateIntRequiredChannelValueData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateIntRequiredChannelValueData :
		ICharacterStateRequiredChannelValueData,
		ICharacterStateValueRequiredChannelValueData
	{
		/// <remarks>
		/// Channel: 'CharacterStatePublicIntChannelData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedValues: 'Int32[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<int> AllowedValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
