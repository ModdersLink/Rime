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
	/// GetKeyConceptEntityData, declared in Beyond, Incom, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison.<br/>
	/// </remarks>
	public interface IGetKeyConceptEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of GetKeyConceptEntityData.PadAxis, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;InputDeviceAxes&gt;: 'InputDeviceAxes[]' from Beyond, Morrison.<br/>
		/// InputDeviceAxes: 'InputDeviceAxes' from Incom.<br/>
		/// </remarks>
		public union PadAxisUnion(IList<InputDeviceAxes>, InputDeviceAxes);

		/// <remarks>
		/// InputGraph: 'InputGraph' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IInputGraph? InputGraph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesToInclude: 'InputUICategory[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<InputUICategory> CategoriesToInclude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadButtons: 'InputDevicePadButtons[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<InputDevicePadButtons> PadButtons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadAxis: 'InputDeviceAxes[]' in Beyond, Morrison, 'InputDeviceAxes' in Incom.<br/>
		/// Flags: none in Beyond, Morrison, Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 26 in Incom.<br/>
		/// </remarks>
		PadAxisUnion PadAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkupImageStyle: 'Rime_TextureMarkupImageStyle' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		Rime_TextureMarkupImageStyle MarkupImageStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MergeInputs: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool MergeInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterInputs: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool FilterInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMap: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		string InputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptVisiblityList: 'GetKeyConceptEntityVisiblityList' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IGetKeyConceptEntityVisiblityList? ConceptVisiblityList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadButton: 'InputDevicePadButtons' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 174 in Incom.<br/>
		/// </remarks>
		InputDevicePadButtons PadButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseButton: 'InputDeviceMouseButtons' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 8 in Incom.<br/>
		/// </remarks>
		InputDeviceMouseButtons MouseButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseAxis: 'InputDeviceAxes' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 26 in Incom.<br/>
		/// </remarks>
		InputDeviceAxes MouseAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyboardKey: 'InputDeviceKeys' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 255 in Incom.<br/>
		/// </remarks>
		InputDeviceKeys KeyboardKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoystickButton: 'InputDevicePadButtons' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 174 in Incom.<br/>
		/// </remarks>
		InputDevicePadButtons JoystickButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoystickAxis: 'InputDeviceAxes' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 26 in Incom.<br/>
		/// </remarks>
		InputDeviceAxes JoystickAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
