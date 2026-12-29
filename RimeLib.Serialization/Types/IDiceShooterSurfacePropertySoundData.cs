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
	/// DiceShooterSurfacePropertySoundData, declared in Casablanca, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IDiceShooterSurfacePropertySoundData :
		IPhysicsMaterialRelationPropertyData
	{
		/// <remarks>
		/// WheelSurfaceWaves: 'WheelSurfaceWaveData' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: { EnterOneShot: null, SlowLoop: null, MediumLoop: null, FastLoop: null, WheelSpinLoop: null, DriftLoop: null, SurfaceAmplitude: 1.0 } in Casablanca, Tunguska, Walrus, { EnterOneShot: null, DriftLoop: null, FastLoop: null, SlowLoop: null, MediumLoop: null, WheelSpinLoop: null, SurfaceAmplitude: 1.0 } in Kingston.<br/>
		/// </remarks>
		IWheelSurfaceWaveData WheelSurfaceWaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
