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
	/// KeybindUIData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IKeybindUIData :
		IUIBaseSelectorChildItem
	{
		/// <remarks>
		/// Keybind: 'KeybindItem' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IKeybindItem? Keybind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
