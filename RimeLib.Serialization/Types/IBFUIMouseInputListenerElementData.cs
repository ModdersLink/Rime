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
	/// BFUIMouseInputListenerElementData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIMouseInputListenerElementData :
		IRimeElementBaseData
	{
		/// <summary>
		/// The type of BFUIMouseInputListenerElementData.MouseButton, which differs between games.
		/// </summary>
		/// <remarks>
		/// DiceUIMouseButton: 'DiceUIMouseButton' from Glacier.<br/>
		/// UIMouseButton: 'UIMouseButton' from Kingston.<br/>
		/// </remarks>
		public union MouseButtonUnion(DiceUIMouseButton, UIMouseButton);

		/// <remarks>
		/// ElementSoundStyle: 'DiceUISoundStyle' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IDiceUISoundStyle? ElementSoundStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseButton: 'DiceUIMouseButton' in Glacier, 'UIMouseButton' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		MouseButtonUnion MouseButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEnabled: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool StartEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumeInput: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ConsumeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fullscreen: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool Fullscreen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
