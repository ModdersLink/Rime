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
	/// FeatureSettings, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IFeatureSettings :
		ISystemSettings
	{
		/// <remarks>
		/// UpgradeKitEnum: 'UpgradeKitTypeAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IUpgradeKitTypeAsset? UpgradeKitEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmmoEnum: 'SharedAmmoTypeAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISharedAmmoTypeAsset? AmmoEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponEnum: 'WeaponTypeAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponTypeAsset? WeaponEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorControllableCategory: 'DiceEntityCategory' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Category: 0 } in Glacier.<br/>
		/// </remarks>
		IDiceEntityCategory SpectatorControllableCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
