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
	/// LevelWebBrowserDescriptionComponent, declared in Casablanca, FC25, Incom, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, FC25, Incom, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ILevelWebBrowserDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// CreateWebBrowser: 'PlatformScalableBool' in Casablanca, FC25, Incom, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in FC25, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: { Default: false, Xenon: false, Ps3: false, Gen4a: false, Gen4b: false, Android: false, iOS: false, OSX: false, Linux: false } in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark, { Default: false, Ios: false, Ps5: false, Nx: false, Ps4: false, Xbsx: false, Linux: false, Xb1: false, Android: false, Osx: false } in FC25, { Xenon: false, Ps3: false, Gen4a: false, iOS: false, Default: false, Gen4b: false, OSX: false, Android: false, Linux: false, Nx: false } in PVZGW3, { Nx: false, Gen4a: false, Linux: false, Ps3: false, iOS: false, Android: false, Xenon: false, Gen4b: false, OSX: false, Default: false } in Roboto.<br/>
		/// </remarks>
		IPlatformScalableBool CreateWebBrowser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
