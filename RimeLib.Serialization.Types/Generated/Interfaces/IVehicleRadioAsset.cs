///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>VehicleRadioAsset, in Havana.</summary>
public interface IVehicleRadioAsset : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	int NumSongs { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Sound { get; set; }
}
