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
	/// UIInputDisplayDefinition, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IUIInputDisplayDefinition
	{
		/// <remarks>
		/// Presentation: 'UIInputPresentationDefinition' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { Texture: null, Text: "" } in Excalibur, Roboto, { TextureReference: { Texture: "" }, Text: "" } in Genesis, { TextureId: "", Text: "" } in Jupiter.<br/>
		/// </remarks>
		IUIInputPresentationDefinition Presentation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputAction: 'UIInputActionData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { WheelButton: 38, Button: 60, InputType: 0, Axis: 27, Key: 255 } in Excalibur, { InputType: 0, Axis: 24, Key: 255, Button: 60 } in Genesis, Jupiter, { Key: 255, WheelButton: 33, Axis: 24, Button: 60, InputType: 0 } in Roboto.<br/>
		/// </remarks>
		IUIInputActionData InputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
