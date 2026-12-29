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
	/// WeaponCharmSpecificSettings, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeaponCharmSpecificSettings
	{
		/// <summary>
		/// The type of WeaponCharmSpecificSettings.CharmUnlock, which differs between games.
		/// </summary>
		/// <remarks>
		/// IUnlockAssetBase?: 'UnlockAssetBase' from Casablanca.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union CharmUnlockUnion(IUnlockAssetBase?, IUnlockAsset?);

		/// <remarks>
		/// CharmUnlock: 'UnlockAssetBase' in Casablanca, 'UnlockAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		CharmUnlockUnion CharmUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharmWidth: 'Vec2' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.005, y: -0.005 } in Casablanca, { X: 0.005, Y: -0.005 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec2 CharmWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
