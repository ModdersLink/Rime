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
	/// PlayWithFriendsXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Play With Friends" in NFS12.<br/>
	/// Default of XPBonus.Description: "100 XP for each friend you play with (max 300)" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Played With Friends" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 100 in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IPlayWithFriendsXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// MaxFriends: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 3 in NFS12.<br/>
		/// </remarks>
		uint MaxFriends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
