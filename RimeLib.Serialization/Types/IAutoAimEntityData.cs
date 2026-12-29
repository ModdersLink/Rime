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
	/// AutoAimEntityData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IAutoAimEntityData :
		IEntityData
	{
		/// <remarks>
		/// FriendlyTeam: 'TeamId' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		TeamId FriendlyTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimDir: 'Vec3' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec3 AimDir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimStartPos: 'Vec3' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Whiteshark.<br/>
		/// </remarks>
		IVec3 AimStartPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChassisWorldTransform: 'LinearTransform' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Whiteshark.<br/>
		/// </remarks>
		ILinearTransform ChassisWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAimFrustumFov: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 15.0 in Whiteshark.<br/>
		/// </remarks>
		float AutoAimFrustumFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAimFocusFrustumFov: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 5.0 in Whiteshark.<br/>
		/// </remarks>
		float AutoAimFocusFrustumFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftLockDeselectAimFrustumFov: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 80.0 in Whiteshark.<br/>
		/// </remarks>
		float SoftLockDeselectAimFrustumFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistFactorAtAutoAimEdge: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.5 in Whiteshark.<br/>
		/// </remarks>
		float AimAssistFactorAtAutoAimEdge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistFactorAtAutoAimFocus: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1.0 in Whiteshark.<br/>
		/// </remarks>
		float AimAssistFactorAtAutoAimFocus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumSizeForInaccurateShots: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 100000.0 in Whiteshark.<br/>
		/// </remarks>
		float MaximumSizeForInaccurateShots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScanDistance: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 100.0 in Whiteshark.<br/>
		/// </remarks>
		float ScanDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoAimBlendFactor: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 1.0 in Whiteshark.<br/>
		/// </remarks>
		float AutoAimBlendFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BulletSpeed: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 2000.0 in Whiteshark.<br/>
		/// </remarks>
		float BulletSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftlockBlendIncDec: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.03 in Whiteshark.<br/>
		/// </remarks>
		float SoftlockBlendIncDec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Active: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool Active
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysAutoAim: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool AlwaysAutoAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSoftlockButtonHeld: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool IsSoftlockButtonHeld
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAnalyticPredictedAimPosition: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: true in Whiteshark.<br/>
		/// </remarks>
		bool UseAnalyticPredictedAimPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScanForTargets: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool ScanForTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
