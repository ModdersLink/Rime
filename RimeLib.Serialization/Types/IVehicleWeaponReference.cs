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
	/// VehicleWeaponReference, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IVehicleWeaponReference :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of VehicleWeaponReference.WeaponBundleHash, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBundleIdHash: 'BundleIdHash' from Genesis.<br/>
		/// IBundleHash: 'BundleHash' from Jupiter.<br/>
		/// </remarks>
		public union WeaponBundleHashUnion(IBundleIdHash, IBundleHash);

		/// <remarks>
		/// VehicleWeaponType: 'VehicleWeaponTypeAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleWeaponTypeAsset? VehicleWeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIProperties: 'UIWeaponData' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IUIWeaponData? UIProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponBundleHash: 'BundleIdHash' in Genesis, 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Hash: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		WeaponBundleHashUnion WeaponBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
