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
	/// KnockbackWeaponComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IKnockbackWeaponComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// KnockbackRadius: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 2.0 in PVZGW1.<br/>
		/// </remarks>
		float KnockbackRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanKnockback: 'KnockbackForce' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { Height: 2.0, BackwardVelocity: 20.0 } in PVZGW1.<br/>
		/// </remarks>
		IKnockbackForce HumanKnockback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIKnockback: 'KnockbackForce' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { Height: 2.0, BackwardVelocity: 20.0 } in PVZGW1.<br/>
		/// </remarks>
		IKnockbackForce AIKnockback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Explosion: 'ExplosionEntityData' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IExplosionEntityData? Explosion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
