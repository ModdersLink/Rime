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
	/// UIIMSettingsAsset, declared in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IUIIMSettingsAsset :
		IAsset
	{
		/// <remarks>
		/// AutoScrollSettings: 'UIAutoScrollTextSettings' in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { ScrollbackMultiplier: 0.5, PixelsPerSecond: 0.2, NoScrollWaitTime: 1.0, FullyScrolledWaitTime: 0.5, MaxScrollTime: 2.0 } in Beyond, Excalibur, FC25, Kingston, Talladega, { NoScrollWaitTime: 1.0, FullyScrolledWaitTime: 0.5, MaxScrollTime: 2.0, PixelsPerSecond: 0.2, ScrollbackMultiplier: 0.5 } in Casablanca, Contact, DAI, Genesis, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { ScrollbackMultiplier: 0.5, PixelsPerSecond: -8.2383885e+34, NoScrollWaitTime: 1.0, FullyScrolledWaitTime: 0.5, MaxScrollTime: 2.0 } in FC26, { NoScrollWaitTime: 1.0, FullyScrolledWaitTime: 0.5, MaxScrollTime: 2.0, PixelsPerSecond: 0.2, ScrollbackMultiplier: 0.5, ScrollWrapSpacingFactor: 2.0, ScaleScrollSpeedByTextHeight: false } in Havana, { PixelsPerSecond: 0.2, FullyScrolledWaitTime: 0.5, ScrollbackMultiplier: 0.5, MaxScrollTime: 2.0, NoScrollWaitTime: 1.0 } in Morrison, { MaxScrollTime: 2.0, ScrollbackMultiplier: 0.5, FullyScrolledWaitTime: 0.5, PixelsPerSecond: 0.2, NoScrollWaitTime: 1.0 } in Roboto.<br/>
		/// </remarks>
		IUIAutoScrollTextSettings AutoScrollSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
