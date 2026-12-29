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
	/// BFAI2NavObstacleComponentData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IBFAI2NavObstacleComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BoundingVolumeOffset: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec3 BoundingVolumeOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoundingVolumeExtentOverride: 'Vec3' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana.<br/>
		/// </remarks>
		IVec3 BoundingVolumeExtentOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Penalty: 'BFAINavObstaclePenalty' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4 in Havana.<br/>
		/// </remarks>
		BFAINavObstaclePenalty Penalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectedLayers: 'PathfindingLayer[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<PathfindingLayer> AffectedLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnInit: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool EnableOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPathfinding: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool IsPathfinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTracking: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool EnableTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTrackRotation: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool EnableTrackRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
