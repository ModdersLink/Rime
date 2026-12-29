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
	/// WSClassRankupMappingData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSClassRankupMappingData :
		IAsset
	{
		/// <remarks>
		/// WSClassRankMap: 'WSClassRankCharacterAssetPair[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWSClassRankCharacterAssetPair> WSClassRankMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
