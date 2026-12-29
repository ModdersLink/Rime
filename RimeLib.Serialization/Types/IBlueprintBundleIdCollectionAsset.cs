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
	/// BlueprintBundleIdCollectionAsset, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IBlueprintBundleIdCollectionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SharedAssetSuperBundle: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "globals" in Excalibur, Roboto.<br/>
		/// </remarks>
		string SharedAssetSuperBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entries: 'BlueprintBundleIdCollectionEntry[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IBlueprintBundleIdCollectionEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
