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
	/// MESoldierMovementComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMESoldierMovementComponentData :
		IMovementComponentData
	{
		/// <remarks>
		/// SoldierMovementBinding: 'MESoldierMovementComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { LocoStyleEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Mirror: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredMirror: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsZooming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverStateEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HipsHeightOffsetFromIK: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeDesiredAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentAnimDrivenFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputRotateX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MovementMagnitude: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceToGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredFacing: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PhysicsState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DelayedPhysicsState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MaxSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMESoldierMovementComponentBinding SoldierMovementBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlindFireLateralMoveMultiplier: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float BlindFireLateralMoveMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlindFireFrontalMoveMultiplier: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float BlindFireFrontalMoveMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementSpeedMultiplierProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MovementSpeedMultiplierProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlidingTimeTreshold: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.2 in Contact.<br/>
		/// </remarks>
		float SlidingTimeTreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsStateSignalDelayedTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.1 in Contact.<br/>
		/// </remarks>
		float PhysicsStateSignalDelayedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceMirroringEnabled: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ForceMirroringEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLowCoverSwap: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool EnableLowCoverSwap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHighCoverSwap: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool EnableHighCoverSwap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepSelectedShoulder: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool KeepSelectedShoulder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
