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
	/// LevelCompletedXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Level Completed Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Level X Completed" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Level [X] Completed Bonus" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 100 in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// </remarks>
	public interface ILevelCompletedXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// Level: 'Chapter' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IChapter? Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
