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
	/// XObjectivesCompleteUnlocker, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of Unlocker.HowToDesc: "Complete [X] objectives to unlock item(s)" in NFS12.<br/>
	/// </remarks>
	public interface IXObjectivesCompleteUnlocker :
		IUnlocker
	{
		/// <remarks>
		/// ObjectivesCompleteCount: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint ObjectivesCompleteCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Playlist: 'Playlist' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IPlaylist? Playlist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
