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
	/// PlayerConceptInputModifierPad, declared in Glacier, Incom, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPlayerConceptInputModifierPad :
		IPlayerConceptInputModifier
	{
		/// <remarks>
		/// Axis: 'InputDeviceAxes' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 56 in Glacier.<br/>
		/// </remarks>
		InputDeviceAxes Axis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Button: 'InputDevicePadButtons' in Glacier, Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus, Whiteshark.<br/>
		/// Default: 60 in Glacier, Kingston, 174 in Incom, 64 in Walrus, Whiteshark.<br/>
		/// </remarks>
		InputDevicePadButtons Button
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
