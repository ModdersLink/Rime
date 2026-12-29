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
	/// UIPartyInvite, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// Default of UIInvite.InviteType: 1 in Whiteshark.<br/>
	/// </remarks>
	public interface IUIPartyInvite :
		IUIInvite
	{
		/// <remarks>
		/// PartyId: 'UInt64' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		ulong PartyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerOnlineId: 'PlayerOnlineId' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IPlayerOnlineId? PlayerOnlineId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
