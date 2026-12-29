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
	/// AppearancePresetItem, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IAppearancePresetItem :
		IDataContainer,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Item: 'AppearanceItemData' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IAppearanceItemData? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation: 'AppearanceItemMaterialVariation' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAppearanceItemMaterialVariation? Variation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemBundle: 'BlueprintBundleReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference ItemBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridesBundle: 'BlueprintBundleReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference OverridesBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overrides: 'AppearanceItemOverrideData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAppearanceItemOverrideData? Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
