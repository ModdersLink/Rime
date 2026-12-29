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
	/// NavObstacleComponentData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface INavObstacleComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BoundingBoxScale: 'Vec3' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec3 BoundingBoxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObstacleType: 'NavObstacleType' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		NavObstacleType ObstacleType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceBeforeUpdate: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.8 in Whiteshark.<br/>
		/// </remarks>
		float MaxDistanceBeforeUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StillMinMotionlessTime: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1.0 in Whiteshark.<br/>
		/// </remarks>
		float StillMinMotionlessTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
