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
	/// UnlockToBlueprintBundle, declared in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IUnlockToBlueprintBundle
	{
		/// <remarks>
		/// UnlockAssetGuid: 'Guid' in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		Guid UnlockAssetGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintBundleReference: 'BlueprintBundleReference' in Casablanca, Contact, Havana, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, PVZGW2, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Casablanca, PVZGW2, Tunguska, Whiteshark, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0 } }, Parents: null, ContainsControllable: false } in Havana, { Parents: null, Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Incom, Walrus.<br/>
		/// </remarks>
		IBlueprintBundleReference BlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFirstPersonOnly: 'Boolean' in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IsFirstPersonOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleName: 'CString' in PVZGW1, Warsaw.<br/>
		/// Flags: LayoutImmutable in PVZGW1, Warsaw.<br/>
		/// Default: "" in PVZGW1, Warsaw.<br/>
		/// </remarks>
		string BundleName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
