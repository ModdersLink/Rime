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
	/// ThirdPersonCameraSettingsData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Walrus, Blittable | ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IThirdPersonCameraSettingsData
	{
		/// <remarks>
		/// PivotOffset: 'Vec3' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 PivotOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentRotationInertia: 'Vec3' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 ParentRotationInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldFocusOffset: 'Vec3' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 WorldFocusOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchLimits: 'AngularLimits' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { MaxAngle: 360.0, MinAngle: -360.0, Cushion: 10.0, CushionSoftness: 0.0, LocalMaxAngle: 45.0, LocalMinAngle: -45.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IAngularLimits PitchLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawLimits: 'AngularLimits' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { MaxAngle: 360.0, MinAngle: -360.0, Cushion: 10.0, CushionSoftness: 0.0, LocalMaxAngle: 45.0, LocalMinAngle: -45.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IAngularLimits YawLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAccInertia: 'InertiaValues' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { InputInertia: 0.8, NoInputInertia: 0.5 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IInertiaValues YawAccInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAccInertia: 'InertiaValues' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { InputInertia: 0.8, NoInputInertia: 0.5 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IInertiaValues PitchAccInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAccInertia: 'InertiaValues' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { InputInertia: 0.8, NoInputInertia: 0.5 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IInertiaValues RollAccInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadFocOffset: 'Vec2' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec2 LookAheadFocOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadPosOffset: 'Vec2' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec2 LookAheadPosOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadInertia: 'Vec2' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.85, y: 0.85 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec2 LookAheadInertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawEntryInputAction: 'Int32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: -1498592706 in Walrus, Whiteshark.<br/>
		/// </remarks>
		int YawEntryInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchEntryInputAction: 'Int32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 109864983 in Walrus, Whiteshark.<br/>
		/// </remarks>
		int PitchEntryInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAngle: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float RollAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotSpeed: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 180.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float RotSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CamStickLength: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 7.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float CamStickLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentLinearInertiaXZ: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float ParentLinearInertiaXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentLinearInertiaY: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float ParentLinearInertiaY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertParentForward: 'Boolean' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: true in Walrus, Whiteshark.<br/>
		/// </remarks>
		bool InvertParentForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTransformOverride: 'Boolean' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: false in Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UseTransformOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertPitchInput: 'Boolean' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: false in Walrus, Whiteshark.<br/>
		/// </remarks>
		bool InvertPitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
