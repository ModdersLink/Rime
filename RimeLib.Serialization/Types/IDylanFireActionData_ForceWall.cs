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
	/// DylanFireActionData_ForceWall, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanFireActionData_ForceWall :
		IDylanFireActionData_Projectile
	{
		/// <remarks>
		/// ExplosionOverrideData: 'ExplosionStatData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { MaxShakeDistance: { Provider: null, Formula: null, DefaultValue: 0.0 }, Lifetime: { Provider: null, Formula: null, DefaultValue: 0.0 }, BlastRadius: { Provider: null, Formula: null, DefaultValue: 0.0 }, BlastAngle: { Provider: null, Formula: null, DefaultValue: 0.0 } } in Morrison.<br/>
		/// </remarks>
		IExplosionStatData ExplosionOverrideData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'StatFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Morrison.<br/>
		/// </remarks>
		IStatFloat MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lifetime: 'StatFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 10.0 } in Morrison.<br/>
		/// </remarks>
		IStatFloat Lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicalResistance: 'StatFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Morrison.<br/>
		/// </remarks>
		IStatFloat PhysicalResistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionDamage: 'DamageStatData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDamageStatData? ExplosionDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileBlocker: 'DylanProjectileBlockerBlueprint' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDylanProjectileBlockerBlueprint? ProjectileBlocker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
