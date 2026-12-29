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
	/// BWProjectileImpactBehaviorData_TrapTemplate, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWProjectileImpactBehaviorData_TrapTemplate :
		IBWProjectileImpactBehaviorDataBaseTemplate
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
		/// HasTrapData: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool HasTrapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
