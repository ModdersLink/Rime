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
	/// BWMovieTrackKeyframe, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWMovieTrackKeyframe :
		IDataContainer
	{
		/// <summary>
		/// The type of BWMovieTrackKeyframe.Movie, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMovieTextureBaseAsset?: 'MovieTextureBaseAsset' from Contact.<br/>
		/// IMovieTextureAsset?: 'MovieTextureAsset' from DAI.<br/>
		/// </remarks>
		public union MovieUnion(IMovieTextureBaseAsset?, IMovieTextureAsset?);

		/// <remarks>
		/// Time: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Movie: 'MovieTextureBaseAsset' in Contact, 'MovieTextureAsset' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		MovieUnion Movie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
