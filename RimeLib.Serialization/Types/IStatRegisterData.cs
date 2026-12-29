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
	/// StatRegisterData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IStatRegisterData
	{
		/// <remarks>
		/// IntScalingData: 'ScalableIntegerData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { LevelOverrides: null, CreatureDifficultyType: 0, LevelGap: 1, ScalingType: 1, LinearModifier: 0, ScalingSource: 0 } in Beyond, { LevelOverrides: null, LevelGap: 1, CreatureDifficultyType: 0, LinearModifier: 0, ScalingSource: 0, ScalingType: 1 } in Morrison.<br/>
		/// </remarks>
		IScalableIntegerData IntScalingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatScalingData: 'ScalableFloatData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { LevelOverrides: null, CreatureDifficultyType: 0, LevelGap: 1, ScalingType: 1, LinearModifier: 0.0, ScalingSource: 0 } in Beyond, { LevelOverrides: null, LevelGap: 1, CreatureDifficultyType: 0, LinearModifier: 0.0, ScalingSource: 0, ScalingType: 1 } in Morrison.<br/>
		/// </remarks>
		IScalableFloatData FloatScalingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatCurveScalingData: 'ScalableFloatCurveData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IScalableFloatCurveData? FloatCurveScalingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatName: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string StatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stat: 'StatKey' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { Category: 0, StatHash: 0, CanAssetBeNull: false } in Beyond, Morrison.<br/>
		/// </remarks>
		IStatKey Stat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Context: 'StatContext' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		StatContext Context
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatNameReflectionHash: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint StatNameReflectionHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
