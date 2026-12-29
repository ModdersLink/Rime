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
	/// AISpringAimingSimulationData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAISpringAimingSimulationData :
		IAIAimingSimulationData
	{
		/// <remarks>
		/// PitchSpring: 'AISpringDamper' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { DampingCoeff: 10.0, SpringConstant: 100.0 } in Glacier, { SpringConstant: 100.0, DampingCoeff: 10.0 } in Kingston.<br/>
		/// </remarks>
		IAISpringDamper PitchSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpring: 'AISpringDamper' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { DampingCoeff: 10.0, SpringConstant: 100.0 } in Glacier, { SpringConstant: 100.0, DampingCoeff: 10.0 } in Kingston.<br/>
		/// </remarks>
		IAISpringDamper YawSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
