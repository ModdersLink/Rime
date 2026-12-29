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
	/// BlueprintStreamingVolume, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface IBlueprintStreamingVolume
	{
		/// <remarks>
		/// Bundle: 'BlueprintBundleReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact.<br/>
		/// </remarks>
		IBlueprintBundleReference Bundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'Int32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamingVolumes: 'ScatterContentStreamingVolume[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IScatterContentStreamingVolume> StreamingVolumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlueprintBundleHash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint BlueprintBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
