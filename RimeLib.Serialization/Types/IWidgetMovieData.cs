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
	/// WidgetMovieData, declared in Casablanca, Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IWidgetMovieData :
		IAsset
	{
		/// <summary>
		/// The type of WidgetMovieData.Video, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMovieTextureBaseAsset?: 'MovieTextureBaseAsset' from Casablanca.<br/>
		/// IMovieTextureAsset?: 'MovieTextureAsset' from Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		public union VideoUnion(IMovieTextureBaseAsset?, IMovieTextureAsset?);

		/// <remarks>
		/// Video: 'MovieTextureBaseAsset' in Casablanca, 'MovieTextureAsset' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		VideoUnion Video
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
