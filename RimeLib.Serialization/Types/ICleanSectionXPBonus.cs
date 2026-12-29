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
	/// CleanSectionXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Clean Section Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Drive a section with no collisions" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Clean Section" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 100 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInSP: true in NFS12.<br/>
	/// </remarks>
	public interface ICleanSectionXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// SectionSpacing: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1609.344 in NFS12.<br/>
		/// </remarks>
		float SectionSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CleanRaceXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 200 in NFS12.<br/>
		/// </remarks>
		uint CleanRaceXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CleanRaceAwardDisplay: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "Clean Race" in NFS12.<br/>
		/// </remarks>
		string CleanRaceAwardDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
