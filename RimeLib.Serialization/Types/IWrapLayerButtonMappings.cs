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
	/// WrapLayerButtonMappings, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IWrapLayerButtonMappings
	{
		/// <summary>
		/// The type of WrapLayerButtonMappings.ModifierButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ModifierButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.ChangeSelectionInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ChangeSelectionInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.MoveUpInStackButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union MoveUpInStackButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.MoveDownInStackButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union MoveDownInStackButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.CameraPitchInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraPitchInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.CameraYawInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraYawInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.ResetCameraButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ResetCameraButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.InsertDecalButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union InsertDecalButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.BackButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union BackButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.HideLayersButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union HideLayersButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.DeleteLayerButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union DeleteLayerButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.ReplaceDecalButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ReplaceDecalButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.MirrorDecalButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union MirrorDecalButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.UndoButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union UndoButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of WrapLayerButtonMappings.RedoButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union RedoButtonUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <remarks>
		/// ModifierButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 154 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ModifierButtonUnion ModifierButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChangeSelectionInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 118 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ChangeSelectionInputUnion ChangeSelectionInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveUpInStackButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 161 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		MoveUpInStackButtonUnion MoveUpInStackButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveDownInStackButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 162 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		MoveDownInStackButtonUnion MoveDownInStackButton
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
		/// InsertDecalButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 83 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		InsertDecalButtonUnion InsertDecalButton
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
		/// HideLayersButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 91 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		HideLayersButtonUnion HideLayersButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeleteLayerButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 79 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		DeleteLayerButtonUnion DeleteLayerButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplaceDecalButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 83 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		ReplaceDecalButtonUnion ReplaceDecalButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirrorDecalButton: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 222 in Genesis, 2009811455 in Roboto.<br/>
		/// </remarks>
		MirrorDecalButtonUnion MirrorDecalButton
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
	}
}
