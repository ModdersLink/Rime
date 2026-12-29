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
	/// GroundDetectionEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IGroundDetectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// PronePoseAdjustBindings: 'PronePoseAdjustBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { RaycastUpdated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneLegDistanceFromGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneLegRaycastDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneLegAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { RaycastUpdated: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProneLegDistanceFromGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		IPronePoseAdjustBinding PronePoseAdjustBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayStartPositionOffset: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 RayStartPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrajectoryForwardFactor: 'Vec3' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IVec3 TrajectoryForwardFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallingBindings: 'FallingBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { FallingDistanceToGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FallHigh: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IFallingBinding FallingBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayLength: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2.5 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float RayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundDistanceRayLength: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 5.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float GroundDistanceRayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallHighThreshold: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float FallHighThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
