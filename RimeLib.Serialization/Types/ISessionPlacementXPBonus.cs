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
	/// SessionPlacementXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Session Placement" in NFS12.<br/>
	/// Default of XPBonus.Description: "Get XP for coming in this range of places in a session" in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface ISessionPlacementXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// MinPosition: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		uint MinPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPosition: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1 in NFS12.<br/>
		/// </remarks>
		uint MaxPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
