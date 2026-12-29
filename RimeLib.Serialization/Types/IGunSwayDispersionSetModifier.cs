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
	/// GunSwayDispersionSetModifier, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IGunSwayDispersionSetModifier :
		IGunSwayModifier
	{
		/// <remarks>
		/// DispersonMinMaxAngleModifiers: 'GunSwayDispersionAngleSetModifier[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IGunSwayDispersionAngleSetModifier> DispersonMinMaxAngleModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unzoomed: 'GunSwayDispersionStancesModifier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Standing: { JumpingSprinting: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } }, Prone: { Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } }, Crouching: { Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } } } in Glacier.<br/>
		/// </remarks>
		IGunSwayDispersionStancesModifier Unzoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoomed: 'GunSwayDispersionStancesModifier' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Standing: { JumpingSprinting: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } }, Prone: { Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } }, Crouching: { Moving: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } }, Stationary: { MaxAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false }, MinAngle: { Addition: 0.0, SecondMultiplier: 1.0, OverrideValue: 0.0, FirstMultiplier: 1.0, UseOverride: false } } } } in Glacier.<br/>
		/// </remarks>
		IGunSwayDispersionStancesModifier Zoomed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
