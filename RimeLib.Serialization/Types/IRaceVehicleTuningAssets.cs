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
	/// RaceVehicleTuningAssets, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleTuningAssets :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TuningConfigData: 'RaceVehicleTuningConfigData[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleTuningConfigData?> TuningConfigData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
