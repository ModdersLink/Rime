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
	/// DofControllerData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IDofControllerData :
		IModifierControllerData
	{
		/// <remarks>
		/// Parameters: 'DofParameters' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { FocusDistance: 2.0, Filter: 4, DofMaxBlur: 1.5, DofNearEnd: 2.0, DofNearStart: 1.0, DofFarStart: 1.0, DofFarEnd: 30.0, Aperture: null } in Contact.<br/>
		/// </remarks>
		IDofParameters Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
