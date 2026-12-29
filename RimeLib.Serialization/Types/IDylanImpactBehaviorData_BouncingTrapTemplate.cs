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
	/// DylanImpactBehaviorData_BouncingTrapTemplate, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanImpactBehaviorData_BouncingTrapTemplate :
		IBWProjectileImpactBehaviorData_BouncingTemplate
	{
		/// <remarks>
		/// TrapData: 'TrapData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { TriggerRadius: null, TrapLifetime: null, ArmTime: null, MaxRandomLifetime: 0.0, MinRandomLifetime: 0.0, DetonateOnTimeout: false, UseRandomLifetime: false, DetonateOnFriendlies: false, DetonateOnDead: true, ActivateImmediately: false } in Morrison.<br/>
		/// </remarks>
		ITrapData TrapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasTrapData: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool HasTrapData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
