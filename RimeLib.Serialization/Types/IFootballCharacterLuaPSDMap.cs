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
	/// FootballCharacterLuaPSDMap, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballCharacterLuaPSDMap :
		IAsset
	{
		/// <remarks>
		/// AssetMap: 'AppearanceSlotPSDAssetMap[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAppearanceSlotPSDAssetMap> AssetMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
