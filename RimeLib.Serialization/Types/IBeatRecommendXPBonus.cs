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
	/// BeatRecommendXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Beat a Recommend Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Get XP beating a recommend" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "ID_XP_AUTOLOG_REC_BEATEN" in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// </remarks>
	public interface IBeatRecommendXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// RivalAwardDisplay: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "ID_XP_AUTOLOG_REC_RIVAL_BEATEN" in NFS12.<br/>
		/// </remarks>
		string RivalAwardDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 500 in NFS12.<br/>
		/// </remarks>
		uint RivalXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
