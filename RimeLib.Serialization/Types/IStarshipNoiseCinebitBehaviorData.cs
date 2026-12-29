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
	/// StarshipNoiseCinebitBehaviorData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipNoiseCinebitBehaviorData :
		ICinebitBehaviorData
	{
		/// <remarks>
		/// SpeedInterpolator: 'CinebitInterpolatorData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ICinebitInterpolatorData? SpeedInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalAmplitudeMultiplierCurve: 'FloatCurveAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurveAsset? GlobalAmplitudeMultiplierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalFrequencyMultiplierCurve: 'FloatCurveAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatCurveAsset? GlobalFrequencyMultiplierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxisNoises: 'StarshipNoiseCinebitBehaviorAxisData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipNoiseCinebitBehaviorAxisData> AxisNoises
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
