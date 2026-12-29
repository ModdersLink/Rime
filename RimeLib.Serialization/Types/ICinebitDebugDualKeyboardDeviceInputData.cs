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
	/// CinebitDebugDualKeyboardDeviceInputData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICinebitDebugDualKeyboardDeviceInputData :
		ICinebitDebugDeviceInputData
	{
		/// <remarks>
		/// NegativeKeyboardKey: 'InputDeviceKeys' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		InputDeviceKeys NegativeKeyboardKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositiveKeyboardKey: 'InputDeviceKeys' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		InputDeviceKeys PositiveKeyboardKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
