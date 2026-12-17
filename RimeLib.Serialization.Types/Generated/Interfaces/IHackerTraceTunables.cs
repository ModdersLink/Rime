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

/// <summary>HackerTraceTunables, in Havana.</summary>
public interface IHackerTraceTunables : IHackerTunablesDuration
{
	/// <summary>In Havana.</summary>
	float DiscoverDuration { get; set; }
	/// <summary>In Havana.</summary>
	bool TraceBeacons { get; set; }
	/// <summary>In Havana.</summary>
	bool TraceDDoSs { get; set; }
	/// <summary>In Havana.</summary>
	int TraceHVTCount { get; set; }
	/// <summary>In Havana.</summary>
	bool TraceLogicBombs { get; set; }
	/// <summary>In Havana.</summary>
	bool TracePings { get; set; }
}
