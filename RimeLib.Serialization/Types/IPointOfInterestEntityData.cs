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
	/// PointOfInterestEntityData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPointOfInterestEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// InterestData: 'PointOfInterestInfo' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Team: 0, InterestType: -1, Radius: 5.0, MaxInterested: -1, MaxInterestedPerTeam: -1, MaxDistance: -1.0, TeamReversed: false } in PVZGW3.<br/>
		/// </remarks>
		IPointOfInterestInfo InterestData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterestValue: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float InterestValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ownerID: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int ownerID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool StartEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnforceOnNavMesh: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool EnforceOnNavMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
