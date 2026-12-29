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
	/// BoolProvider_Platform, declared in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBoolProvider_Platform :
		IBoolProvider
	{
		/// <remarks>
		/// Platforms: 'PlatformScalableBool' in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, FC25, FC26, Glacier, Madden25, Madden26, Morrison, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Ios: false, Default: false, Stadia: false, Osx: false, Xb1: false, Ps5: false, Xbsx: false, Nx: false, Ps4: false, Android: false, Linux: false } in Beyond, { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Contact, PVZGW2, { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false } in DAI, { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, Madden25, { Ios: false, Default: false, Xbsx: false, Osx: false, Xb1: false, Ps5: false, Sprout: false, Nx: false, Ps4: false, Android: false, Linux: false } in FC26, Madden26, { Xb1: false, Ios: false, Ps5: false, Default: false, Xbsx: false, Linux: false, Sprout: false, Android: false, Nx: false, Ps4: false, Osx: false } in Glacier, { Ios: false, Nx: false, Default: false, Stadia: false, Android: false, Ps5: false, Xbsx: false, Osx: false, Ps4: false, Linux: false, Xb1: false } in Morrison, { Xenon: false, Ps3: false, Gen4a: false, iOS: false, Default: false, Gen4b: false, OSX: false, Android: false, Linux: false, Nx: false } in PVZGW3.<br/>
		/// </remarks>
		IPlatformScalableBool Platforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
