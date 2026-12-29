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
	/// MECSMAction_MassEffectField, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_MassEffectField :
		IMECSMAction
	{
		/// <remarks>
		/// AttractionOffset: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 AttractionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractionLocation: 'TransformProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITransformProvider? AttractionLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractionOrientation: 'TransformProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITransformProvider? AttractionOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargets: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat MaxTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultipleTargetOffsets: 'Vec2[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IVec2> MultipleTargetOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultipleTargetOffsetsRad: 'Vec2[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IVec2> MultipleTargetOffsetsRad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistToTarget: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxDistToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistToTarget: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MinDistToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpiralRatio: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float SpiralRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearDistance: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat NearDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearSpeed: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat NearSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarDistance: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat FarDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarSpeed: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat FarSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttractSpeed: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxAttractSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearLateralSpeed: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? NearLateralSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarLateralSpeed: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? FarLateralSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularDamping: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat AngularDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearDamping: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat LinearDamping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLinearSpeed: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxLinearSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngularSpeed: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxAngularSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityLerpTime: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat GravityLerpTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideMass: 'ScaledFloat' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DefaultValue: 0.0, AdditiveModifiers: null, MultiplicativeModifiers: null } in Contact.<br/>
		/// </remarks>
		IScaledFloat OverrideMass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearVelocity: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? LinearVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearVelocityDuration: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float LinearVelocityDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocity: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? AngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocityDuration: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float AngularVelocityDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAttraction: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool UseAttraction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractToCasterTarget: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AttractToCasterTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZeroVelocityOnExit: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ZeroVelocityOnExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CancelAttractionAtMinDist: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool CancelAttractionAtMinDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperSeek: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool SuperSeek
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditiveVelocity: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AdditiveVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableGravity: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool DisableGravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
