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
	/// CheckpointRaceBehaviorEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface ICheckpointRaceBehaviorEntityData :
		IBehaviorBaseEntityData
	{
		/// <remarks>
		/// CurrentCheckpointIndex: 'UInt32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		uint CurrentCheckpointIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpcomingCheckpoint: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IVec3 UpcomingCheckpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowingCheckpoint: 'Vec3' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IVec3 FollowingCheckpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseNavMesh: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool UseNavMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
