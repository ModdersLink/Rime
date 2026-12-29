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
	/// DamagePlayerOverTimeEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IDamagePlayerOverTimeEntityData :
		IDamagePlayerOverTimeBaseData,
		IEntityData
	{
		/// <remarks>
		/// DamageOverTime: 'DamageOverTimeData' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { DoTDuration: 5.0, DoTTickDuration: 0.5, DoTTickDamage: 10, DoTSuppressionValue: 0.0, DoTSuppressionType: 0, DamageMaterial: { Packed: 0 }, UnlockAsset: null } in Casablanca, { DoTDuration: 5.0, DoTTickDuration: 0.5, DoTTickDamage: 10, DoTSuppressionValue: 0.0, DoTSuppressionType: 0, DamageMaterial: { Packed: 0 }, UnlockAsset: null, DoTDamageShielded: false, DoTDamageFriendly: false } in Tunguska.<br/>
		/// </remarks>
		IDamageOverTimeData DamageOverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1 in Tunguska.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageOrigin: 'LinearTransform' in Tunguska.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Tunguska.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Tunguska.<br/>
		/// </remarks>
		new ILinearTransform DamageOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0 in Tunguska.<br/>
		/// </remarks>
		new TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerIsDamageGiver: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		new bool OwnerIsDamageGiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
