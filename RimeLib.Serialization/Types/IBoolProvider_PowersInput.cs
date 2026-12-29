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
	/// BoolProvider_PowersInput, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBoolProvider_PowersInput :
		IMEBoolProvider
	{
		/// <remarks>
		/// SpecificPower: 'MEPowerTag' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEPowerTag? SpecificPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'InputTreeInputState' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1 in Contact.<br/>
		/// </remarks>
		InputTreeInputState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
