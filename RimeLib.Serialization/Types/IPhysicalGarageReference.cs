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
	/// PhysicalGarageReference, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IPhysicalGarageReference :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// GarageInfo: 'PhysicalGarageInfo' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { RichPresenceContext: 0, PhysicalGarageMediumNameId: "", PhysicalGarageShortNameId: "", PhysicalGarageLongNameId: "" } in Roboto.<br/>
		/// </remarks>
		IPhysicalGarageInfo GarageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GarageBundleHash: 'BundleIdHash' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Hash: 0 } in Roboto.<br/>
		/// </remarks>
		IBundleIdHash GarageBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleReference: 'BlueprintBundleReference' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { Parents: null, Settings: { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleReference BundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
