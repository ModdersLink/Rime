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
	/// TurretTargetComputerEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ITurretTargetComputerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 2 in Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingLocatorWS: 'LinearTransform' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus.<br/>
		/// </remarks>
		ILinearTransform TargetingLocatorWS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransformOverride: 'LinearTransform' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus.<br/>
		/// </remarks>
		ILinearTransform TargetTransformOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPositionOverride: 'Vec3' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus.<br/>
		/// </remarks>
		IVec3 TargetPositionOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetVelocityOverride: 'Vec3' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus.<br/>
		/// </remarks>
		IVec3 TargetVelocityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAngularVelocityOverride: 'Vec3' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus.<br/>
		/// </remarks>
		IVec3 TargetAngularVelocityOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTargetTags: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint RequiredTargetTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingConeAngle: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 45.0 in Walrus.<br/>
		/// </remarks>
		float TargetingConeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingRangeMax: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 750.0 in Walrus.<br/>
		/// </remarks>
		float TargetingRangeMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingRangeMin: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 25.0 in Walrus.<br/>
		/// </remarks>
		float TargetingRangeMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSpeed: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 600.0 in Walrus.<br/>
		/// </remarks>
		float ProjectileSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAccuracyAngle: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 5.0 in Walrus.<br/>
		/// </remarks>
		float MaxAccuracyAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccuracyUpdateTime: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.25 in Walrus.<br/>
		/// </remarks>
		float AccuracyUpdateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRetargetTime: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1.0 in Walrus.<br/>
		/// </remarks>
		float MinRetargetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseImprovedPredictedAim: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool UseImprovedPredictedAim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetOverride: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool UseTargetOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckTargetVisibility: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool CheckTargetVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
