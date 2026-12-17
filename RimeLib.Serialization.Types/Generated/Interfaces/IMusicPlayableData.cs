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

/// <summary>MusicPlayableData, in Havana, Warsaw.</summary>
public interface IMusicPlayableData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	uint BeatsPerBar { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint BeatsPerMinute { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Pitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint PlayCount { get; set; }
}
