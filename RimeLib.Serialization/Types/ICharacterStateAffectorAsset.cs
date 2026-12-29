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
	/// CharacterStateAffectorAsset, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// RankData: 'CharacterStateAffectorData[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateAffectorData> RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetChannels: 'CharacterStateChannelValueData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ICharacterStateChannelValueData?> SetChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
