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
	/// SpeedBasedMovement, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Jupiter, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ISpeedBasedMovement
	{
		/// <remarks>
		/// HighSpeedShakeParams: 'HighSpeedShake' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Power: 2.0, MinimumSpeedForShake: 100.0, Amplitude: 1.2, Frequency: 1.0, MaximumSpeedForShake: 180.0 } in Excalibur, { Amplitude: 1.2, Frequency: 1.0, MaximumSpeedForShake: 180.0, MinimumSpeedForShake: 100.0, Power: 2.0 } in Genesis, Jupiter, { MaximumSpeedForShake: 180.0, Power: 2.0, Frequency: 1.0, MinimumSpeedForShake: 100.0, Amplitude: 1.2 } in Roboto.<br/>
		/// </remarks>
		IHighSpeedShake HighSpeedShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBasedMovementTopSpeed: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 50.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SpeedBasedMovementTopSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBasedMovementStartSpeed: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SpeedBasedMovementStartSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSpeedLookAtPositionHeight: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.45 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HighSpeedLookAtPositionHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSpeedBackwardMovementLimit: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: -1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HighSpeedBackwardMovementLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSpeedRestPositionHeight: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.75 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HighSpeedRestPositionHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
