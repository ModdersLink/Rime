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
	/// WrapLayerControllerEntityData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IWrapLayerControllerEntityData :
		IEntityData
	{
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
		/// AllowReplaceDecal: 'Boolean' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		bool AllowReplaceDecal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ButtonMappings: 'WrapLayerButtonMappings' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { ModifierButton: 154, ChangeSelectionInput: 118, MoveUpInStackButton: 161, MoveDownInStackButton: 162, CameraPitchInput: 120, CameraYawInput: 121, ResetCameraButton: 138, InsertDecalButton: 83, BackButton: 92, HideLayersButton: 91, DeleteLayerButton: 79, ReplaceDecalButton: 83, MirrorDecalButton: 222, UndoButton: 137, RedoButton: 138 } in Genesis, { DeleteLayerButton: 2009811455, ReplaceDecalButton: 2009811455, CameraPitchInput: 2009811455, ModifierButton: 2009811455, CameraYawInput: 2009811455, InsertDecalButton: 2009811455, BackButton: 2009811455, MoveDownInStackButton: 2009811455, UndoButton: 2009811455, MoveUpInStackButton: 2009811455, HideLayersButton: 2009811455, RedoButton: 2009811455, ResetCameraButton: 2009811455, MirrorDecalButton: 2009811455, ChangeSelectionInput: 2009811455 } in Roboto.<br/>
		/// </remarks>
		IWrapLayerButtonMappings ButtonMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutorepeatData: 'AnalogAutorepeatData' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { DelayBeforeFirstRepeat: 0.33, SlowRepeatInterval: 0.1, FastRepeatInterval: 0.05, MinDeflection: 0.1, SlowZoneDeflection: 0.5 } in Genesis, { FastRepeatInterval: 0.05, SlowZoneDeflection: 0.5, SlowRepeatInterval: 0.1, MinDeflection: 0.1, DelayBeforeFirstRepeat: 0.33 } in Roboto.<br/>
		/// </remarks>
		IAnalogAutorepeatData AutorepeatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
