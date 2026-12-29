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
	/// CleanPassXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Clean Pass" in NFS12.<br/>
	/// Default of XPBonus.Description: "Pass a player without hitting them" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Clean Pass" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 50 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface ICleanPassXPBonus :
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
