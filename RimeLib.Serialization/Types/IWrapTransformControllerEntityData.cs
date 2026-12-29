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
	/// WrapTransformControllerEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IWrapTransformControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputModifiers: 'WrapTransformInputModifiers' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Rotation: 30.0, Offset: 0.005, Scale: 0.005 } in Excalibur, { Offset: 0.005, Scale: 0.005, Rotation: 30.0 } in Genesis, { Rotation: 30.0, Scale: 0.005, Offset: 0.005 } in Roboto.<br/>
		/// </remarks>
		IWrapTransformInputModifiers InputModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FineControlInputModifiers: 'WrapTransformInputModifiers' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Rotation: 30.0, Offset: 0.005, Scale: 0.005 } in Excalibur, { Offset: 0.005, Scale: 0.005, Rotation: 30.0 } in Genesis, { Rotation: 30.0, Scale: 0.005, Offset: 0.005 } in Roboto.<br/>
		/// </remarks>
		IWrapTransformInputModifiers FineControlInputModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputDelta: 'Vec2' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec2 InputDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlsRotation: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float ControlsRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PulseModeSwitchDelay: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.5 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float PulseModeSwitchDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAddDecal: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool AllowAddDecal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateCCW: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool RotateCCW
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateCW: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool RotateCW
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleLeft: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ScaleLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsingFineControlInput: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool UsingFineControlInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleRight: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ScaleRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleDown: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ScaleDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsingNonUniformScale: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool UsingNonUniformScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleUp: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool ScaleUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ButtonMappings: 'WrapTransformButtonMappings' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PrimaryModifierButton: 154, SecondaryModifierButton: 156, MoveVerticalInput: 118, MoveHorizontalInput: 117, RotateCWButton: 155, RotateCCWButton: 153, ScaleUpButton: 161, ScaleDownButton: 162, ScaleLeftButton: 163, ScaleRightButton: 164, NonUniformScaleModifierButtonType: 0, DuplicateLayerButton: 91, DuplicateLayerModifierButtonType: 0, AddDecalButton: 91, BackButton: 92, ConfirmButton: 222, ShowLayersButton: 83, ChangeColorButton: 79, CameraPitchInput: 120, CameraYawInput: 121, ResetCameraButton: 138, ResetCameraModifierButtonType: 1, ResetDecalButton: 138, ResetDecalModifierButtonType: 0, ShowHelpButton: 137, UndoButton: 137, RedoButton: 138, UndoRedoModifierButtonType: 0, FineControlModifierButtonType: 1 } in Genesis, { ResetDecalModifierButtonType: 0, UndoRedoModifierButtonType: 0, ConfirmButton: 2009811455, CameraYawInput: 2009811455, PrimaryModifierButton: 2009811455, RotateCCWButton: 2009811455, DuplicateLayerButton: -1384368388, FineControlModifierButtonType: 1, ScaleRightButton: 2009811455, ScaleDownButton: 2009811455, ResetCameraModifierButtonType: 1, SecondaryModifierButton: 2009811455, CameraPitchInput: 2009811455, DuplicateLayerModifierButtonType: 0, ChangeColorButton: 2009811455, RedoButton: 2009811455, UndoButton: 2009811455, MoveHorizontalInput: 2009811455, AddDecalButton: 2009811455, NonUniformScaleModifierButtonType: 0, ResetCameraButton: 2009811455, ScaleLeftButton: 2009811455, ShowLayersButton: 2009811455, ScaleUpButton: 2009811455, ResetDecalButton: 2009811455, RotateCWButton: 2009811455, BackButton: 2009811455, ShowHelpButton: 2009811455, MoveVerticalInput: 2009811455 } in Roboto.<br/>
		/// </remarks>
		IWrapTransformButtonMappings ButtonMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
