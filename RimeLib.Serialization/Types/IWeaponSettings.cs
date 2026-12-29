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
	/// WeaponSettings, declared in Casablanca, Glacier, Kingston, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
	/// Default of SystemSettings.Name: "WeaponSettings" in Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IWeaponSettings :
		ISystemSettings
	{
		/// <remarks>
		/// ProjectileCullingHeightPadding: 'Float32' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, Blittable in Glacier.<br/>
		/// Default: 200.0 in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		float ProjectileCullingHeightPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableProjectileCulling: 'Boolean' in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Pamplona, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool EnableProjectileCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiceAIShootAtBoneCollision: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool DiceAIShootAtBoneCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponLightsActiveOnSpawn: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool WeaponLightsActiveOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
