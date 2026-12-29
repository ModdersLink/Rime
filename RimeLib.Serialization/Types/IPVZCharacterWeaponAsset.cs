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
	/// PVZCharacterWeaponAsset, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterWeaponAsset :
		IWeaponAsset
	{
		/// <remarks>
		/// WeaponBlueprintBundleReference: 'BlueprintBundleReference' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { Parents: null, Settings: { Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in PVZGW3.<br/>
		/// </remarks>
		IBlueprintBundleReference WeaponBlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
