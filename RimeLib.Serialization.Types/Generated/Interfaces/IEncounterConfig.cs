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

/// <summary>EncounterConfig, in Havana.</summary>
public interface IEncounterConfig : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint MaxEngagingCount { get; set; }
	/// <summary>In Havana.</summary>
	bool UseCorridorAssignment { get; set; }
	/// <summary>In Havana.</summary>
	List<IEncounterZoneConfig> Zones { get; set; }
}
