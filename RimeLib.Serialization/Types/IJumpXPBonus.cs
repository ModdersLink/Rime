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
	/// JumpXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Jump Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Get Air for over 2 seconds" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Jump Bonus" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 100 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IJumpXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// AwardTime: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 2.0 in NFS12.<br/>
		/// </remarks>
		float AwardTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
