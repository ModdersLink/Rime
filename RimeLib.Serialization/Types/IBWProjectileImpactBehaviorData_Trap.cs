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
	/// BWProjectileImpactBehaviorData_Trap, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileImpactBehaviorData_Trap :
		IBWProjectileImpactBehaviorDataBase
	{
		/// <remarks>
		/// TrapData: 'TrapData' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { TriggerRadius: 1.0, TrapLifetime: 0.0, MaxRandomLifetime: 0.0, MinRandomLifetime: 0.0, ArmTime: 1.0, DetonateOnFriendlies: false, ActivateImmediately: false, DetonateOnDead: true, DetonateOnTimeout: false, UseRandomLifetime: false } in Beyond, { TriggerRadius: null, TrapLifetime: null, ArmTime: null, MaxRandomLifetime: 0.0, MinRandomLifetime: 0.0, DetonateOnTimeout: false, UseRandomLifetime: false, DetonateOnFriendlies: false, DetonateOnDead: true, ActivateImmediately: false } in Morrison.<br/>
		/// </remarks>
		ITrapData TrapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerRadius: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float TriggerRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float ArmTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonateOnFriendlies: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool DetonateOnFriendlies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
