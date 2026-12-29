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
	/// RaceVehiclePerformanceModifierData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehiclePerformanceModifierData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PerformanceModifications: 'RaceVehiclePerformanceModificationItemData[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceModificationItemData> PerformanceModifications
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
