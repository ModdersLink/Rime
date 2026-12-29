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
	/// BattleAINavObstacleComponentData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IBattleAINavObstacleComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BoundingVolumeOffset: 'Vec3' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IVec3 BoundingVolumeOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundingVolumeExtentOverride: 'Vec3' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IVec3 BoundingVolumeExtentOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundingVolumePadding: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 1.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 BoundingVolumePadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Penalty: 'AINavObstaclePenalty' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 4 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		AINavObstaclePenalty Penalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectedLayers: 'AIPathfindingLayer[]' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<AIPathfindingLayer> AffectedLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtrapolateDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 5.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ExtrapolateDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 2.5 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ReplaceDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceAngle: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 20.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float ReplaceAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnInit: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPathfinding: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool IsPathfinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTracking: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTrackRotation: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableTrackRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMovementObstacle: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableMovementObstacle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
