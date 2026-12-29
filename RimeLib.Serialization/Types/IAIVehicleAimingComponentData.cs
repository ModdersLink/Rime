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
	/// AIVehicleAimingComponentData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAIVehicleAimingComponentData :
		IAimInputComponentData,
		IGameComponentData
	{
		/// <remarks>
		/// TargetPositionOverride: 'Vec3' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 TargetPositionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchConstraints: 'AIVehicleAimingConstraints' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { MinAngle: -45.0, MaxAngle: 45.0, MaxDelta: 25.0 } in Casablanca, { MinAngle: -45.0, MaxAngle: 45.0, Offset: 0.0, MaxDelta: 25.0 } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IAIVehicleAimingConstraints PitchConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawConstraints: 'AIVehicleAimingConstraints' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { MinAngle: -45.0, MaxAngle: 45.0, MaxDelta: 25.0 } in Casablanca, { MinAngle: -45.0, MaxAngle: 45.0, Offset: 0.0, MaxDelta: 25.0 } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IAIVehicleAimingConstraints YawConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoseInterestTime: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 15.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LoseInterestTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAiming: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool EnableAiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetPositionOverride: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool UseTargetPositionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimThroughShootSpace: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool AimThroughShootSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponRotationWorldTransform: 'LinearTransform' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ILinearTransform WeaponRotationWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponPitchLocalOffset: 'Vec3' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IVec3 WeaponPitchLocalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchOffset: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float PitchOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawOffset: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float YawOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchVelocity: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 45.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float PitchVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawVelocity: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 45.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float YawVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitch: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 360.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYaw: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 360.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseChildComponents: 'Boolean' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UseChildComponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBaseTransform: 'LinearTransform' in Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Whiteshark.<br/>
		/// </remarks>
		ILinearTransform WeaponBaseTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingSignals: 'AimingComponentBinding' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// Default: { Yaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Pitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSearchAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Whiteshark.<br/>
		/// </remarks>
		IAimingComponentBinding AimingSignals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
