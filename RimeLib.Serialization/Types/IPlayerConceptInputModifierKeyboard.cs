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
	/// PlayerConceptInputModifierKeyboard, declared in Glacier, Incom, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPlayerConceptInputModifierKeyboard :
		IPlayerConceptInputModifier
	{
		/// <remarks>
		/// Key: 'InputDeviceKeys' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: 255 in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		InputDeviceKeys Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
