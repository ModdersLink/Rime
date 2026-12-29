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
	/// BlueprintBundleSettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable | ValueType in Jupiter, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IBlueprintBundleSettings
	{
		/// <remarks>
		/// BundleSettingsInfo: 'BundleSettingsInfo' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, Blittable in Havana.<br/>
		/// Default: { GroupName: "", GroupIdentifier: 0 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega, { GroupIdentifier: 0, GroupName: "" } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, { GroupIdentifier: 0 } in Havana.<br/>
		/// </remarks>
		IBundleSettingsInfo BundleSettingsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Heap: 'BundleHeapInfo' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } in Beyond, Dingo, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, PVZGW3, Talladega, { HeapType: 3, InitialSize: 0, AllowGrow: true } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { InitialSize: 0, HeapType: -644799530, AllowGrow: true } in Dingo_1.0.32.5, Morrison, Roboto.<br/>
		/// </remarks>
		IBundleHeapInfo Heap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicBundle: 'Boolean' in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: false in Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool DynamicBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
