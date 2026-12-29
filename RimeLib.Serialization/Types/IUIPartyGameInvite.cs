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
	/// UIPartyGameInvite, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// Default of UIInvite.InviteType: 2 in Whiteshark.<br/>
	/// </remarks>
	public interface IUIPartyGameInvite :
		IUIInvite
	{
		/// <remarks>
		/// GameId: 'UInt64' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		ulong GameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
