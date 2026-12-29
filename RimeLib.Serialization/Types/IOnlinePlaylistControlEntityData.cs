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
	/// OnlinePlaylistControlEntityData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IOnlinePlaylistControlEntityData :
		IEntityData
	{
		/// <remarks>
		/// OfflineListData: 'UIPlaylist' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IUIPlaylist? OfflineListData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
