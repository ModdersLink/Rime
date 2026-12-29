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
	/// DirtyPassXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Dirty Pass" in NFS12.<br/>
	/// Default of XPBonus.Description: "Pass a player after hitting" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Dirty Pass" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 25 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IDirtyPassXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// CollisionTimeout: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 5.0 in NFS12.<br/>
		/// </remarks>
		float CollisionTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
