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
	/// RapidPassXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Rapid Pass" in NFS12.<br/>
	/// Default of XPBonus.Description: "Pass a player within [PassWithinSeconds] of another player" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Rapid Pass" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 100 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IRapidPassXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// PassWithinSeconds: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 3.0 in NFS12.<br/>
		/// </remarks>
		float PassWithinSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
