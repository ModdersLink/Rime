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
	/// ExitToMenuReason, declared in Beyond, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Venice, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum ExitToMenuReason
	{
		/// <remarks>MOHW: 0.</remarks>
		ExitToMenuReason_None,

		/// <remarks>MOHW: 1.</remarks>
		ExitToMenuReason_UserDisconnected,

		/// <remarks>MOHW: 2.</remarks>
		ExitToMenuReason_DisconnectedFromServer,

		/// <remarks>MOHW: 3.</remarks>
		ExitToMenuReason_UnableToConnectToServer,

		/// <remarks>MOHW: 4.</remarks>
		ExitToMenuReason_ClientDisconnected,

		/// <remarks>MOHW: 5.</remarks>
		ExitToMenuReason_FirstPartyConnectionFailed,

		/// <remarks>MOHW: 6.</remarks>
		ExitToMenuReason_MissingContent,

		/// <remarks>MOHW: 7.</remarks>
		ExitToMenuReason_Banned,

		/// <remarks>MOHW: 8.</remarks>
		ExitToMenuReason_Inactivity,

		/// <remarks>MOHW: 9.</remarks>
		ExitToMenuReason_ContentRemoved,

		/// <remarks>MOHW: 10.</remarks>
		ExitToMenuReason_KickedByPunkbuster,

		/// <remarks>MOHW: 11.</remarks>
		ExitToMenuReason_PartyLeaderLeaveGame,

		/// <remarks>MOHW: 12.</remarks>
		ExitToMenuReason_GameNotPatched
	}
}
