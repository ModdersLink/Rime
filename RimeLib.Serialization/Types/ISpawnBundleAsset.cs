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
	/// SpawnBundleAsset, declared in Contact, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Walrus.<br/>
	/// </remarks>
	public interface ISpawnBundleAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Template: 'AssetTemplate' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAssetTemplate? Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bundle: 'BlueprintBundleReference' in Contact, Walrus.<br/>
		/// Flags: none in Contact, Walrus.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact.<br/>
		/// </remarks>
		IBlueprintBundleReference Bundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
