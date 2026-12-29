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
	/// RaceVehiclePerformanceTuningData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehiclePerformanceTuningData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PerformanceTunings: 'RaceVehiclePerformanceTuningItemData[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceTuningItemData> PerformanceTunings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
