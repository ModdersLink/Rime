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
	/// GunSwayDispersionStancesModifier, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IGunSwayDispersionStancesModifier
	{
		/// <remarks>
		/// Standing: 'GunSwayDispersionStandingSetModifier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { JumpingSprinting: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } } in Glacier.<br/>
		/// </remarks>
		IGunSwayDispersionStandingSetModifier Standing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prone: 'GunSwayDispersionNonStandingSetModifier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } } in Glacier.<br/>
		/// </remarks>
		IGunSwayDispersionNonStandingSetModifier Prone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Crouching: 'GunSwayDispersionNonStandingSetModifier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } } in Glacier.<br/>
		/// </remarks>
		IGunSwayDispersionNonStandingSetModifier Crouching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
