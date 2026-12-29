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
	/// PhotonInterfaceEntityData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPhotonInterfaceEntityData :
		IEntityData
	{
		/// <remarks>
		/// PickerParams: 'FriendPickerParams' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Heading: "", EmptyDescription: "", Description: "", EmptyHeading: "", ShowPresence: false, IncludeOfflinePlayers: false, IncludePartyPlayers: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IFriendPickerParams PickerParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalSectionName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string CriticalSectionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
