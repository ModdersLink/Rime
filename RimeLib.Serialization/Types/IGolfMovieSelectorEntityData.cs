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
	/// GolfMovieSelectorEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfMovieSelectorEntityData :
		IEntityData
	{
		/// <remarks>
		/// MovieName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string MovieName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playlist: 'MoviePlaylistAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IMoviePlaylistAsset? Playlist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
