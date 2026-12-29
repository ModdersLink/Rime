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
	/// VehicleLiveryReference, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IVehicleLiveryReference :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of VehicleLiveryReference.LiveryBundleHash, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBundleIdHash: 'BundleIdHash' from Genesis.<br/>
		/// IBundleHash: 'BundleHash' from Jupiter.<br/>
		/// </remarks>
		public union LiveryBundleHashUnion(IBundleIdHash, IBundleHash);

		/// <remarks>
		/// LiveryBundleHash: 'BundleIdHash' in Genesis, 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Hash: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		LiveryBundleHashUnion LiveryBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
