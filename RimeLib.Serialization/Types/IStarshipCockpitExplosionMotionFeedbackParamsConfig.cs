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
	/// StarshipCockpitExplosionMotionFeedbackParamsConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of StarshipCockpitMotionFeedbackConfig.Looping: true in Incom.<br/>
	/// </remarks>
	public interface IStarshipCockpitExplosionMotionFeedbackParamsConfig :
		IStarshipCockpitMotionFeedbackConfig
	{
		/// <remarks>
		/// LoopingMagnitudeFactorCurve: 'StarshipCockpitCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipCockpitCurve? LoopingMagnitudeFactorCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceMagnitudeFactorCurve: 'StarshipCockpitCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipCockpitCurve? DistanceMagnitudeFactorCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoopIterations: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint LoopIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseMagnitudeFactor: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float BaseMagnitudeFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
