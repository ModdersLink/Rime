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
	/// TwinkleBundledVideos, declared in Casablanca, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ITwinkleBundledVideos :
		IAsset
	{
		/// <summary>
		/// The type of TwinkleBundledVideos.Movies, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMovieTextureBaseAsset?&gt;: 'MovieTextureBaseAsset[]' from Casablanca, Tunguska.<br/>
		/// IList&lt;IMovieTextureAsset?&gt;: 'MovieTextureAsset[]' from Warsaw.<br/>
		/// </remarks>
		public union MoviesUnion(IList<IMovieTextureBaseAsset?>, IList<IMovieTextureAsset?>);

		/// <remarks>
		/// Movies: 'MovieTextureBaseAsset[]' in Casablanca, Tunguska, 'MovieTextureAsset[]' in Warsaw.<br/>
		/// Flags: none in Casablanca, Tunguska, Warsaw.<br/>
		/// </remarks>
		MoviesUnion Movies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
