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
	/// BlueprintBundleReferenceInfo, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IBlueprintBundleReferenceInfo
	{
		/// <remarks>
		/// Name: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleHash: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint BundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Heap: 'BundleHeapInfo' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { HeapType: 3, InitialSize: 0, AllowGrow: true } in DAI.<br/>
		/// </remarks>
		IBundleHeapInfo Heap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleSettingsInfo: 'BundleSettingsInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { GroupIdentifier: 0, GroupName: "" } in DAI.<br/>
		/// </remarks>
		IBundleSettingsInfo BundleSettingsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentSharedBundleHashes: 'UInt32[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<uint> ParentSharedBundleHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
