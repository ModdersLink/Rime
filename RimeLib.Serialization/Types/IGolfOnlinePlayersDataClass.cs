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
	/// GolfOnlinePlayersDataClass, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfOnlinePlayersDataClass :
		IDataContainer
	{
		/// <remarks>
		/// PlayersDataList: 'GolfOnlinePlayerData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfOnlinePlayerData?> PlayersDataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
