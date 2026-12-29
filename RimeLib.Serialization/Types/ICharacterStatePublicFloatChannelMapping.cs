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
	/// CharacterStatePublicFloatChannelMapping, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStatePublicFloatChannelMapping :
		ICharacterStatePublicChannelMapping
	{
		/// <remarks>
		/// PublicChannel: 'CharacterStatePublicFloatChannelData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? PublicChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channel: 'FloatChannelData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IFloatChannelData? Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
