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
	/// PVZUIGameGroupInfo, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZUIGameGroupInfo :
		IDataContainer
	{
		/// <remarks>
		/// GameGroupInfo: 'PVZUIGameGroupStatus' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { GameId: 0, HostId: 0, GroupName: "", PlayerCount: 0, PlayerCapacity: 0, GameMode: "", MapName: "", MapDescription: "", PlayerNames: null, HostName: "", Joinable: false } in PVZGW2, { GameId: 0, HostId: 0, PlayerNames: null, PlayerCapacity: 0, PlayerCount: 0, GameMode: "", MapName: "", GroupName: "", MapDescription: "", HostName: "", Joinable: false } in PVZGW3.<br/>
		/// </remarks>
		IPVZUIGameGroupStatus GameGroupInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
