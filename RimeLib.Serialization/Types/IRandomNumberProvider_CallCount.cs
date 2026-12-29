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
	/// RandomNumberProvider_CallCount, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRandomNumberProvider_CallCount :
		IRandomNumberProvider_WithDataSeed
	{
		/// <remarks>
		/// CountVariableKey: 'UInt32' in Glacier, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Glacier, Morrison.<br/>
		/// </remarks>
		uint CountVariableKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
