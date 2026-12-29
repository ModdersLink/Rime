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
	/// IndirectFireWeaponData, declared in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IIndirectFireWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <remarks>
		/// Dispersion: 'IndirectFireDispersionData' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Default: { MaxAngle: 10.0, MinAngle: 0.1, DispersionAimMove: 5.0, DispersionAimMoveThreshold: 0.01, DispersionFiring: 5.0, DispersionDeployment: 5.0, DecreasePerSecond: 3.0 } in Casablanca, Havana, Tunguska, Warsaw, { MaxAngle: 10.0, DecreasePerSecond: 3.0, DispersionAimMove: 5.0, DispersionDeployment: 5.0, DispersionFiring: 5.0, MinAngle: 0.1, DispersionAimMoveThreshold: 0.01 } in Glacier, { DecreasePerSecond: 3.0, MaxAngle: 10.0, DispersionDeployment: 5.0, DispersionAimMoveThreshold: 0.01, MinAngle: 0.1, DispersionAimMove: 5.0, DispersionFiring: 5.0 } in Kingston.<br/>
		/// </remarks>
		IIndirectFireDispersionData Dispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayBeforeAimingCamera: 'Float32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Havana, Tunguska, Warsaw, 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DelayBeforeAimingCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeStaticModelInHitPredictionCheck: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IncludeStaticModelInHitPredictionCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
