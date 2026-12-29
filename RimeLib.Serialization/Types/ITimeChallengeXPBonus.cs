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
	/// TimeChallengeXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Time Challenge" in NFS12.<br/>
	/// Default of XPBonus.Description: "Beat the clock in a section, get xp" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Time Challenge" in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface ITimeChallengeXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// Bonus: 'TimeChallengeBonus[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<ITimeChallengeBonus> Bonus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
