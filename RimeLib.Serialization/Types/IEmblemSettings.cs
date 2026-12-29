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
	/// EmblemSettings, declared in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of SystemSettings.Name: "Emblems" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IEmblemSettings :
		ISystemSettings
	{
		/// <remarks>
		/// EmblemSize: 'PlatformScalableInt' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { Default: 256, Xenon: 128, Ps3: 128, Gen4a: 256, Gen4b: 256, Android: 128, iOS: 128, OSX: 128, Linux: 256 } in Casablanca, Tunguska, { Xb1: 256, Ios: 256, Ps5: 256, Default: 256, Xbsx: 256, Linux: 256, Sprout: 256, Android: 256, Nx: 256, Ps4: 256, Osx: 256 } in Glacier, { Default: 256, Xenon: 128, Ps3: 128, Gen4a: 256, Gen4b: 256 } in Havana, PVZGW1, Warsaw, { Ios: 256, Default: 256, Stadia: 256, Osx: 256, Xb1: 256, Ps5: 256, Xbsx: 256, Nx: 256, Ps4: 256, Android: 256, Linux: 256 } in Kingston.<br/>
		/// </remarks>
		IPlatformScalableInt EmblemSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
