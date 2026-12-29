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
	/// BWAnimationControlledComponentData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWAnimationControlledComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AnimationBinding: 'BWAnimationControlledComponentBinding' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, none in DAI.<br/>
		/// Default: { AnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CannedAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSetPositionRigOp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, { AnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CannedAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredMovementDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableAntCollisionTest: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSliding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrimaryCollisionPlaneNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrimaryCollisionPlanePoint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSecondaryCollisionPlane: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SecondaryCollisionPlaneNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SecondaryCollisionPlanePoint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TrajectoryAnimationScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimationDrivesPhysicsInternal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimationDrivesPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSetPositionRigOp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableAnimationDrivenCollision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI.<br/>
		/// </remarks>
		IBWAnimationControlledComponentBinding AnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTerrainTraversalAngle: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 55.0 in DAI.<br/>
		/// </remarks>
		float MaxTerrainTraversalAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
