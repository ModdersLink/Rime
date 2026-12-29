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
	/// RadialKnockbackWeaponComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IRadialKnockbackWeaponComponentData :
		IRadialDamageWeaponComponentData
	{
		/// <remarks>
		/// Force: 'KnockbackForce' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { Height: 2.0, BackwardVelocity: 20.0 } in PVZGW1.<br/>
		/// </remarks>
		IKnockbackForce Force
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
