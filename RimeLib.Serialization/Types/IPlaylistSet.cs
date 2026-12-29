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
	/// PlaylistSet, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IPlaylistSet :
		IAsset
	{
		/// <remarks>
		/// DefaultPlaylist: 'Playlist' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IPlaylist? DefaultPlaylist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaylistArrays: 'PlaylistArray[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IPlaylistArray> PlaylistArrays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
