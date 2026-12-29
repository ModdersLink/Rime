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
	/// LaunchableActivityTestData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILaunchableActivityTestData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// BlueprintBundleReference: 'BlueprintBundleReference' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", AutoLoadBundles: null, ParentBlueprintBundleReference: null, Parents: null, ContainsControllable: false } in Glacier.<br/>
		/// </remarks>
		IBlueprintBundleReference BlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string TestName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
