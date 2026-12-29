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
	/// LogitechLEDSettings, declared in Casablanca, Glacier, Kingston, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
	/// </remarks>
	public interface ILogitechLEDSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Enable: 'Boolean' in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Morrison, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectStartWaitTime: 'Float32' in Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Walrus.<br/>
		/// Default: 0.05 in Morrison, Walrus.<br/>
		/// </remarks>
		float EffectStartWaitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
