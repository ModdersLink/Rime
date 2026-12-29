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
	/// PhotoModeButtonMappings, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IPhotoModeButtonMappings
	{
		/// <summary>
		/// The type of PhotoModeButtonMappings.ControlCameraInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union ControlCameraInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraThrottleInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraThrottleInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraStrafeInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraStrafeInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraHeightDownInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraHeightDownInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraHeightUpInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraHeightUpInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraYawInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraYawInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraPitchInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraPitchInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraZoomInInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraZoomInInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraZoomOutInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraZoomOutInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraRollLeftInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraRollLeftInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <summary>
		/// The type of PhotoModeButtonMappings.CameraRollRightInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// InputConceptIdentifiers: 'InputConceptIdentifiers' from Genesis.<br/>
		/// InputConceptIdentifier: 'InputConceptIdentifier' from Roboto.<br/>
		/// </remarks>
		public union CameraRollRightInputUnion(InputConceptIdentifiers, InputConceptIdentifier);

		/// <remarks>
		/// ControlCameraInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 15 in Genesis, 784055950 in Roboto.<br/>
		/// </remarks>
		ControlCameraInputUnion ControlCameraInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraThrottleInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 118 in Genesis, 105005597 in Roboto.<br/>
		/// </remarks>
		CameraThrottleInputUnion CameraThrottleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraStrafeInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 117 in Genesis, 105005383 in Roboto.<br/>
		/// </remarks>
		CameraStrafeInputUnion CameraStrafeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraHeightDownInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 116 in Genesis, -1612928757 in Roboto.<br/>
		/// </remarks>
		CameraHeightDownInputUnion CameraHeightDownInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraHeightUpInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 115 in Genesis, 105004956 in Roboto.<br/>
		/// </remarks>
		CameraHeightUpInputUnion CameraHeightUpInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraYawInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 121 in Genesis, 1725679496 in Roboto.<br/>
		/// </remarks>
		CameraYawInputUnion CameraYawInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraPitchInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 120 in Genesis, 1725679497 in Roboto.<br/>
		/// </remarks>
		CameraPitchInputUnion CameraPitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraZoomInInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 161 in Genesis, 1199597385 in Roboto.<br/>
		/// </remarks>
		CameraZoomInInputUnion CameraZoomInInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraZoomOutInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 162 in Genesis, 690968670 in Roboto.<br/>
		/// </remarks>
		CameraZoomOutInputUnion CameraZoomOutInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRollLeftInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 163 in Genesis, 690691511 in Roboto.<br/>
		/// </remarks>
		CameraRollLeftInputUnion CameraRollLeftInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRollRightInput: 'InputConceptIdentifiers' in Genesis, 'InputConceptIdentifier' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 164 in Genesis, 1348521964 in Roboto.<br/>
		/// </remarks>
		CameraRollRightInputUnion CameraRollRightInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuUpInput: 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 2 in Genesis.<br/>
		/// </remarks>
		InputConceptIdentifiers MenuUpInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuDownInput: 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 3 in Genesis.<br/>
		/// </remarks>
		InputConceptIdentifiers MenuDownInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuLeftInput: 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 4 in Genesis.<br/>
		/// </remarks>
		InputConceptIdentifiers MenuLeftInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MenuRightInput: 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 5 in Genesis.<br/>
		/// </remarks>
		InputConceptIdentifiers MenuRightInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowHideFiltersInput: 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 89 in Genesis.<br/>
		/// </remarks>
		InputConceptIdentifiers ShowHideFiltersInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackInput: 'InputConceptIdentifiers' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 92 in Genesis.<br/>
		/// </remarks>
		InputConceptIdentifiers BackInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
