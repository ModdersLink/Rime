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
	/// FeaturedEventStarted, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IFeaturedEventStarted :
		IBindrOutEventContextData
	{
		/// <remarks>
		/// FeaturedPlaylist: 'GameModePlaylistAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistAsset? FeaturedPlaylist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
