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
	/// WrapTransformButtonMappings, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IWrapTransformButtonMappings
	{
		/// <summary>
		/// The type of WrapTransformButtonMappings.PrimaryModifierButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union PrimaryModifierButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.SecondaryModifierButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union SecondaryModifierButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.MoveVerticalInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union MoveVerticalInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.MoveHorizontalInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union MoveHorizontalInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.RotateCWButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union RotateCWButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.RotateCCWButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union RotateCCWButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ScaleUpButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ScaleUpButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ScaleDownButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ScaleDownButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ScaleLeftButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ScaleLeftButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ScaleRightButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ScaleRightButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.DuplicateLayerButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union DuplicateLayerButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.AddDecalButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union AddDecalButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.BackButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union BackButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ConfirmButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ConfirmButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ShowLayersButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ShowLayersButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ChangeColorButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ChangeColorButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.CameraPitchInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraPitchInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.CameraYawInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraYawInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ResetCameraButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ResetCameraButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ResetDecalButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ResetDecalButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.ShowHelpButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ShowHelpButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.UndoButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union UndoButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapTransformButtonMappings.RedoButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union RedoButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <remarks>
		/// PrimaryModifierButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 154 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		PrimaryModifierButtonUnion PrimaryModifierButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryModifierButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 156 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		SecondaryModifierButtonUnion SecondaryModifierButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveVerticalInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 118 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		MoveVerticalInputUnion MoveVerticalInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveHorizontalInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 117 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		MoveHorizontalInputUnion MoveHorizontalInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateCWButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 155 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		RotateCWButtonUnion RotateCWButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateCCWButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 153 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		RotateCCWButtonUnion RotateCCWButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleUpButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 161 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ScaleUpButtonUnion ScaleUpButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleDownButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 162 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ScaleDownButtonUnion ScaleDownButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleLeftButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 163 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ScaleLeftButtonUnion ScaleLeftButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleRightButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 164 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ScaleRightButtonUnion ScaleRightButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonUniformScaleModifierButtonType: 'WrapEditorModifierButton' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		WrapEditorModifierButton NonUniformScaleModifierButtonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DuplicateLayerButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 91 in Genesis, -1384368388 in Roboto.<br/>
		/// </remarks>
		DuplicateLayerButtonUnion DuplicateLayerButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DuplicateLayerModifierButtonType: 'WrapEditorModifierButton' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		WrapEditorModifierButton DuplicateLayerModifierButtonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddDecalButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 91 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		AddDecalButtonUnion AddDecalButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 92 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		BackButtonUnion BackButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfirmButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 222 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ConfirmButtonUnion ConfirmButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowLayersButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 83 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ShowLayersButtonUnion ShowLayersButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChangeColorButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 79 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ChangeColorButtonUnion ChangeColorButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraPitchInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 120 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		CameraPitchInputUnion CameraPitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraYawInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 121 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		CameraYawInputUnion CameraYawInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetCameraButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 138 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ResetCameraButtonUnion ResetCameraButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetCameraModifierButtonType: 'WrapEditorModifierButton' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1 in Genesis, Roboto.<br/>
		/// </remarks>
		WrapEditorModifierButton ResetCameraModifierButtonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetDecalButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 138 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ResetDecalButtonUnion ResetDecalButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetDecalModifierButtonType: 'WrapEditorModifierButton' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		WrapEditorModifierButton ResetDecalModifierButtonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHelpButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 137 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ShowHelpButtonUnion ShowHelpButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndoButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 137 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		UndoButtonUnion UndoButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RedoButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 138 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		RedoButtonUnion RedoButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndoRedoModifierButtonType: 'WrapEditorModifierButton' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		WrapEditorModifierButton UndoRedoModifierButtonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FineControlModifierButtonType: 'WrapEditorModifierButton' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1 in Genesis, Roboto.<br/>
		/// </remarks>
		WrapEditorModifierButton FineControlModifierButtonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
