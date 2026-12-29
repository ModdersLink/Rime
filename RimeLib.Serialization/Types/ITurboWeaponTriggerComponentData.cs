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
	/// TurboWeaponTriggerComponentData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface ITurboWeaponTriggerComponentData :
		IWeaponTriggerComponentData
	{
		/// <remarks>
		/// MinimumSafeDistance: 'MinimumSafeDistanceAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 200.0, High: 200.0 } in Jupiter.<br/>
		/// </remarks>
		IMinimumSafeDistanceAbilityRange MinimumSafeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurvatureTolerance: 'CurvatureToleranceAbilityRange' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Low: 0.003, High: 0.003 } in Jupiter.<br/>
		/// </remarks>
		ICurvatureToleranceAbilityRange CurvatureTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
