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
	/// SwaybarTuningConfigData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISwaybarTuningConfigData :
		IRaceVehicleTuningConfigData
	{
		/// <remarks>
		/// AntiRollBarsFrontTuning: 'PerformanceTuningItemData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { PerformanceTuningData: null, SliderRangeMax: 10, SliderRangeMin: 0 } in Excalibur, { SliderRangeMax: 10, SliderRangeMin: 0, PerformanceTuningData: null } in Genesis, { PerformanceTuningData: null, SliderRangeMin: 0, SliderRangeMax: 10 } in Roboto.<br/>
		/// </remarks>
		IPerformanceTuningItemData AntiRollBarsFrontTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntiRollBarsRearTuning: 'PerformanceTuningItemData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { PerformanceTuningData: null, SliderRangeMax: 10, SliderRangeMin: 0 } in Excalibur, { SliderRangeMax: 10, SliderRangeMin: 0, PerformanceTuningData: null } in Genesis, { PerformanceTuningData: null, SliderRangeMin: 0, SliderRangeMax: 10 } in Roboto.<br/>
		/// </remarks>
		IPerformanceTuningItemData AntiRollBarsRearTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
