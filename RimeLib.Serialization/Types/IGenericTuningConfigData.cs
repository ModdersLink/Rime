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
	/// GenericTuningConfigData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IGenericTuningConfigData :
		IRaceVehicleTuningConfigData
	{
		/// <remarks>
		/// PerformanceTuning: 'PerformanceTuningItemData' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// Default: { PerformanceTuningData: null, SliderRangeMax: 10, SliderRangeMin: 0 } in Excalibur, { PerformanceTuningData: null, SliderRangeMin: 0, SliderRangeMax: 10 } in Roboto.<br/>
		/// </remarks>
		IPerformanceTuningItemData PerformanceTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnApply: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool ResetOnApply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
