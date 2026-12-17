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

/// <summary>UIVehicleCompData, in Havana, Venice, Warsaw.</summary>
public interface IUIVehicleCompData : IUIComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float MaxRangeMeterDistance { get; set; }
	int RangeMeterUpdatesPerSecond { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDetailedRangeMeterQuery { get; set; }
}
