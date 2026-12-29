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
	/// CompleteObjectiveUnlocker, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of Unlocker.HowToDesc: "Complete objective to unlock item(s)" in NFS12.<br/>
	/// </remarks>
	public interface ICompleteObjectiveUnlocker :
		IUnlocker
	{
		/// <remarks>
		/// Playlist: 'Playlist' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IPlaylist? Playlist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Objective: 'GameplayObjective' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IGameplayObjective? Objective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
