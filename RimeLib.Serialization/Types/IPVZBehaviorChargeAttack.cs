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
	/// PVZBehaviorChargeAttack, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// Default of PVZBehavior.BehaviorIdentifier: -242535744 in PVZGW2.<br/>
	/// Default of PVZBehavior.Name: "Charge Attack" in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZBehaviorChargeAttack :
		IPVZBehavior
	{
		/// <remarks>
		/// ChargeBuff: 'BuffData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBuffData? ChargeBuff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TauntTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.25 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float TauntTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxChargeTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxChargeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSlot: 'Int32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2 in PVZGW2, -1 in PVZGW3.<br/>
		/// </remarks>
		int WeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAttackDist: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float ForceAttackDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostAttackTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 2.5 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PostAttackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
