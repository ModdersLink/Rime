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
	/// PVZCharacterComponentInteractionData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterComponentInteractionData :
		IPVZInteractionData
	{
		/// <remarks>
		/// POIData: 'PointOfInterestInfo' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Team: 0, InterestType: -1, Radius: 5.0, MaxInterested: -1, MaxInterestedPerTeam: -1, MaxDistance: -1.0, TeamReversed: false } in PVZGW3.<br/>
		/// </remarks>
		IPointOfInterestInfo POIData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresSameTeam: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool RequiresSameTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
