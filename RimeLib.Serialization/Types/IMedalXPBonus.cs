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
	/// MedalXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Medal Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Get XP for your medal" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "[INSERT COLOUR]Medal Bonus" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 100 in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// </remarks>
	public interface IMedalXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// Medal: 'ChallengeMedal' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 4 in NFS12.<br/>
		/// </remarks>
		ChallengeMedal Medal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
