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
	/// WSChallengeServerBackendData, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface IWSChallengeServerBackendData :
		IPresenceBackendData,
		IServerBackendData
	{
		/// <remarks>
		/// PeerCreateParameters: 'GameParametersData' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IGameParametersData? PeerCreateParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
