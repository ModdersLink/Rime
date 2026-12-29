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
	/// MileMarkerXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Mile Marker Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Get XP based on position at milemarker" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: " [POSITION]" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 50 in NFS12.<br/>
	/// Default of XPBonus.AwardInGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IMileMarkerXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// BaseXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 50 in NFS12.<br/>
		/// </remarks>
		uint BaseXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionBonusXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 10 in NFS12.<br/>
		/// </remarks>
		uint PositionBonusXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MileMarkerSpacing: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 1609.344 in NFS12.<br/>
		/// </remarks>
		float MileMarkerSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
