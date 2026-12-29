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
	/// KeyBindingsEntityData, declared in Beyond, Incom, Morrison, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IKeyBindingsEntityData :
		IEntityData
	{
		/// <remarks>
		/// DeviceTypeSortOrder: 'KeyBindingActionType[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<KeyBindingActionType> DeviceTypeSortOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sections: 'KeybindingSection[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IKeybindingSection> Sections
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
		/// MaxNumKeyboardMouseEntries: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 2 in Beyond, Morrison.<br/>
		/// </remarks>
		int MaxNumKeyboardMouseEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumControllerEntries: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 1 in Beyond, Morrison.<br/>
		/// </remarks>
		int MaxNumControllerEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMap: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string InputMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeybindingStampSlot: 'InputActionMapSlot' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		InputActionMapSlot KeybindingStampSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeybindingDefaultSlot: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int KeybindingDefaultSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwapThumbsticks: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool SwapThumbsticks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
