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
	/// VehicleSelectRestrictionSettingsAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IVehicleSelectRestrictionSettingsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Settings: 'VehicleSelectRestrictionSettings' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { AllowedRaceVehicleIds: null, ImpoundedRaceVehicleStringId: "", DisallowedVehicleCustomizationIds: null, DisallowedRaceVehicleIds: null, DisallowedVehicleCustomizationStringId: "", DisallowedRaceVehicleStringId: "", JackedRaceVehicleStringId: "", AllowedVehicleCustomizationIds: null, GarageToUse: 0, IgnoreJackedVehicleStatus: true, AllowImpoundedVehicles: true, DisplayDisallowedVehiclesInVehicleSelect: false } in Excalibur.<br/>
		/// </remarks>
		IVehicleSelectRestrictionSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
