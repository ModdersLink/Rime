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

/// <summary>HackerLogicBombTunables, in Havana.</summary>
public interface IHackerLogicBombTunables : IHackerTunablesDurationMaxInPlay
{
	/// <summary>In Havana.</summary>
	bool ApplyToBackdoors { get; set; }
	/// <summary>In Havana.</summary>
	bool ApplyToDDoSs { get; set; }
	/// <summary>In Havana.</summary>
	bool ApplyToModeObjectives { get; set; }
	/// <summary>In Havana.</summary>
	bool ApplyToPings { get; set; }
}
