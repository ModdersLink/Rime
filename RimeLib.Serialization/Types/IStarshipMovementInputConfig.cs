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
	/// StarshipMovementInputConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom.<br/>
	/// </remarks>
	public interface IStarshipMovementInputConfig
	{
		/// <remarks>
		/// SteerPowerCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? SteerPowerCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottlePowerCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? ThrottlePowerCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollPowerCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? RollPowerCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputKick: 'StarshipMovementInputKickConfig' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { SteerKickOverallStrength: 0.35, SteerKickMinimumSteerValue: 0.4, SteerKickMaximumSteerValue: 1.0, SteerKickMinimumInputVelocity: 0.2, SteerKickMaximumInputVelocity: 0.75, ThrottleInputKick: 0.2, RollInputKick: 0.2 } in Incom.<br/>
		/// </remarks>
		IStarshipMovementInputKickConfig InputKick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAngleZone: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 120.0 in Incom.<br/>
		/// </remarks>
		float YawAngleZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAngleZone: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 120.0 in Incom.<br/>
		/// </remarks>
		float PitchAngleZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollAngleZone: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 120.0 in Incom.<br/>
		/// </remarks>
		float RollAngleZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleAngleZone: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 90.0 in Incom.<br/>
		/// </remarks>
		float ThrottleAngleZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
