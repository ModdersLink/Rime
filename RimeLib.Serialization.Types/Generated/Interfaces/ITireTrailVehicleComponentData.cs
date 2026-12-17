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

/// <summary>TireTrailVehicleComponentData, in Warsaw.</summary>
public interface ITireTrailVehicleComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	List<ITireTrailConfiguration> TireSetData { get; set; }
}
