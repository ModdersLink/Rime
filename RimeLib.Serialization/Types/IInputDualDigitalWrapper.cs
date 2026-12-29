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
	/// InputDualDigitalWrapper, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IInputDualDigitalWrapper :
		IBaseInputAnalogWrapper
	{
		/// <remarks>
		/// NegativeIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 262 in Contact.<br/>
		/// </remarks>
		InputTreeIntent NegativeIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositiveIntent: 'InputTreeIntent' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 262 in Contact.<br/>
		/// </remarks>
		InputTreeIntent PositiveIntent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
