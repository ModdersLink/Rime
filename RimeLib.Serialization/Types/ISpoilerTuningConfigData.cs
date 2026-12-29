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
	/// SpoilerTuningConfigData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISpoilerTuningConfigData :
		IRaceVehicleTuningConfigData
	{
		/// <remarks>
		/// DownforceTuning: 'PerformanceTuningItemData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// Default: { PerformanceTuningData: null, SliderRangeMax: 10, SliderRangeMin: 0 } in Excalibur, { SliderRangeMax: 10, SliderRangeMin: 0, PerformanceTuningData: null } in Genesis, { PerformanceTuningData: null, SliderRangeMin: 0, SliderRangeMax: 10 } in Roboto.<br/>
		/// </remarks>
		IPerformanceTuningItemData DownforceTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
