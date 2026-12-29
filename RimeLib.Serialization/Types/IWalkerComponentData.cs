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
	/// WalkerComponentData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWalkerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// NetworkedJoints: 'NetworkedJointInfo[]' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<INetworkedJointInfo> NetworkedJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BindPoseLocalTransforms: 'LinearTransform[]' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ILinearTransform> BindPoseLocalTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkerSignals: 'WalkerBinding' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Walrus, none in Whiteshark.<br/>
		/// Default: { LeftFootPlanted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightFootPlanted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftFrontFootPlanted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightFrontFootPlanted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IWalkerBinding WalkerSignals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationData: 'WalkerNavigationData' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { ObstacleVelocityThreshold: 5.0, ObstacleDetectionLength: 4.0, ObstaclePreventionLength: 4.5, ObstacleDetectionAngle: 18.0, ObstaclePreventionAngle: 40.0, ObstacleRayStartHeight: 4.0, ObstacleAddVelocity: 2.0, SupportRayStart: 4.0, SupportRayEnd: -2.0, SupportRay1ForwardOffset: 0.56, SupportRay1LeftOffset: 0.0, SupportRay2ForwardOffset: -0.24, SupportRay2LeftOffset: 0.56, SupportRay3ForwardOffset: -0.24, SupportRay3LeftOffset: -0.56, SupportFollowTerrainInertia: 1.0, SupportRayCollisionLayer: 29, EnableObstacleDetection: false } in Walrus, { ObstacleVelocityThreshold: 5.0, ObstacleDetectionLength: 4.0, ObstaclePreventionLength: 4.5, ObstacleDetectionAngle: 18.0, ObstaclePreventionAngle: 40.0, ObstacleRayStartHeight: 4.0, ObstacleAddVelocity: 2.0, SupportRayStart: 4.0, SupportRayEnd: -2.0, SupportRay1ForwardOffset: 0.56, SupportRay1LeftOffset: 0.0, SupportRay2ForwardOffset: -0.24, SupportRay2LeftOffset: 0.56, SupportRay3ForwardOffset: -0.24, SupportRay3LeftOffset: -0.56, SupportFollowTerrainInertia: 1.0, EnableObstacleDetection: false } in Whiteshark.<br/>
		/// </remarks>
		IWalkerNavigationData NavigationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
