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
	/// LootContainerBlueprintEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ILootContainerBlueprintEntityData :
		ILootContainerEntityData
	{
		/// <remarks>
		/// ItemBlueprintBundleRef: 'BlueprintBundleReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Beyond.<br/>
		/// </remarks>
		IBlueprintBundleReference ItemBlueprintBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
