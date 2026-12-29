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
	/// FasterThanFriendsXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Faster Than Friends" in NFS12.<br/>
	/// Default of XPBonus.Description: "+5 XP for each friend you beat in Section" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Faster Than %d Friends" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 5 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// </remarks>
	public interface IFasterThanFriendsXPBonus :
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
		/// FormattedAwardDisplay: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "Faster Than %d Friends" in NFS12.<br/>
		/// </remarks>
		string FormattedAwardDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SectionEveryXPercent: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 20 in NFS12.<br/>
		/// </remarks>
		uint SectionEveryXPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
