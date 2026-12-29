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
	/// SpectateEntry, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISpectateEntry
	{
		/// <remarks>
		/// Player: 'PlayerInfo' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { GameGroupStatus: { JoinPermission: 1, InvitePermission: 1, GroupId: 0, _field_0x3a84e3c8: 0, _field_0x32ed4835: 0, IsAdmin: false, IsSuspended: false, _field_0xe548865a: { Id: 0 }, _field_0x82b08a92: false, GroupPermission: 0 }, EaPlayerId: { Id: 0 }, EntityId: "", Name: "", _field_0xf2f9b4a2: null, Platform: 0, PlatformLogo: 0, PlayerUid: 0, Id: 0, _field_0xa297bdb3: false, _field_0xa98821f9: false, _field_0x2d16d370: false, _field_0xa8eb1146: false } in Dingo, { GameGroupStatus: { JoinPermission: 1, InvitePermission: 1, GroupId: 0, GroupCount: 0, GroupCapacity: 0, IsAdmin: false, IsSuspended: false, _field_0x9bcfd36c: { Id: 0 }, _field_0xa3e14bc2: false, GroupPermission: 0 }, EntityId: "", _field_0x294e6117: null, Name: "", EaPlayerId: { Id: 0 }, Platform: 0, PlayerUid: 0, PlatformLogo: 0, Id: 0, _field_0x4d67cb03: false, _field_0x1f7e9217: false, _field_0xba6c3d3a: false, _field_0x3e3fac40: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlayerInfo Player
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectateCount: 'Int32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		int SpectateCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
