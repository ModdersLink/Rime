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
	/// EventConnectionTargetType, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum EventConnectionTargetType
	{
		/// <remarks>MOHW: 0.</remarks>
		EventConnectionTargetType_Invalid,

		/// <remarks>MOHW: 1.</remarks>
		EventConnectionTargetType_ClientAndServer,

		/// <remarks>MOHW: 2.</remarks>
		EventConnectionTargetType_Client,

		/// <remarks>MOHW: 3.</remarks>
		EventConnectionTargetType_Server,

		/// <remarks>MOHW: 4.</remarks>
		EventConnectionTargetType_NetworkedClient,

		/// <remarks>MOHW: 5.</remarks>
		EventConnectionTargetType_NetworkedClientAndServer
	}
}
