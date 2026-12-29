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
	/// WeaponTriggerComponentData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IWeaponTriggerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// FireInterval: 'FireIntervalAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 5.0, High: 5.0 } in Jupiter.<br/>
		/// </remarks>
		IFireIntervalAbilityRange FireInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireProbability: 'FireProbabilityAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 0.002, High: 0.002 } in Jupiter.<br/>
		/// </remarks>
		IFireProbabilityAbilityRange FireProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassiveFireProbability: 'PassiveFireProbabilityAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 0.0, High: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IPassiveFireProbabilityAbilityRange PassiveFireProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumSpeed: 'MinimumSpeedAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 15.0, High: 15.0 } in Jupiter.<br/>
		/// </remarks>
		IMinimumSpeedAbilityRange MinimumSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventTimeBeforeWeaponsFree: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 10.0 in Jupiter.<br/>
		/// </remarks>
		float EventTimeBeforeWeaponsFree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnProjectiles: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool TriggerOnProjectiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnOpponents: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool TriggerOnOpponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnNeutrals: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool TriggerOnNeutrals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
