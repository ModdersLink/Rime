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
	/// DriftingXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Drifting" in NFS12.<br/>
	/// Default of XPBonus.Description: "Every 5 Meters Drifting" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Drifting" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 5 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IDriftingXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// MultiplierXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 5 in NFS12.<br/>
		/// </remarks>
		uint MultiplierXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardEveryMeters: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 5.0 in NFS12.<br/>
		/// </remarks>
		float AwardEveryMeters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
