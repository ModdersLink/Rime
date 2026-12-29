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
	/// MovementComponentData, declared in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMovementComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// MoveToTransform: 'LinearTransform' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform MoveToTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementBinding: 'MovementComponentBinding' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, Incom, Walrus, none in Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { AnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FeedbackCollisions: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableAnimationControlledCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableAnimationControlExitVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceVelocityMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KeepGravityActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TrajectoryCorrectionPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TrajectoryNeedsCorrection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Incom, Tunguska, Walrus, Whiteshark, { AnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FeedbackCollisions: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableAnimationControlledCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableAnimationControlExitVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceVelocityMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact, Havana, PVZGW1, Warsaw, { AnimationControlled: { AssetId: -1 } } in NFS12, Venice.<br/>
		/// </remarks>
		IMovementComponentBinding MovementBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampVelocity: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 30.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ClampVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToTargetList: 'MoveToTargetData[]' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IMoveToTargetData> MoveToTargetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToTargetIndex: 'Int32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int MoveToTargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampExitSpeed: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 7.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float ClampExitSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FeedTrajectoryCorrectionsThroughGameState: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool FeedTrajectoryCorrectionsThroughGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSidePhysicsControlled: 'Boolean' in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ClientSidePhysicsControlled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementBindingShared: 'MovementComponentSharedBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { MovingToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IMovementComponentSharedBinding MovementBindingShared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAnimationControlled: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableAnimationControlled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAnimatedCamera: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableAnimatedCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGravityActive: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableGravityActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
