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
	/// StarshipAccelerationOffsetModifierCinebitBehaviorData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipAccelerationOffsetModifierCinebitBehaviorData :
		ICinebitBehaviorData
	{
		/// <remarks>
		/// AngularVelocity: 'StarshipAngularVelocityVectorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { DriftMultiplier: { x: 1.0, y: 1.0, z: 1.0 }, VelocityInterpolator: null, MultiplierInterpolator: null, AngularVelocityYawScaleXOffset: 0.0, AngularVelocityYawScaleZOffset: 0.0, AngularVelocityPitchScaleYOffset: 0.0, AngularVelocityPitchScaleZOffset: 0.0, AngularVelocityRollScaleXOffset: 0.0, AngularVelocityRollScaleYOffset: 0.0 } in Incom.<br/>
		/// </remarks>
		IStarshipAngularVelocityVectorData AngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearVelocity: 'StarshipLinearVelocityVectorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Multiplier: { x: 0.0, y: 0.0, z: 0.0 }, DriftMultiplier: { x: 1.0, y: 1.0, z: 1.0 }, VelocityInterpolator: null, MultiplierInterpolator: null } in Incom.<br/>
		/// </remarks>
		IStarshipLinearVelocityVectorData LinearVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
