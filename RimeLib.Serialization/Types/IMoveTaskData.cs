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
	/// MoveTaskData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IMoveTaskData
	{
		/// <remarks>
		/// WantedPos: 'Vec3' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: { x: -44444.0, y: -44444.0, z: -44444.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 WantedPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float WaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverTune: 'PVZMoverTuneOverride' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZMoverTuneOverride? MoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlmostFinishedDistance: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 3.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float AlmostFinishedDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool OnlySignalAlmostFinishedWhenMovingTowardsWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
