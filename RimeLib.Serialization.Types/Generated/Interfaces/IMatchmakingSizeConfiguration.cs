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

/// <summary>MatchmakingSizeConfiguration, in Havana, Venice, Warsaw.</summary>
public interface IMatchmakingSizeConfiguration : IEbxSerializable
{
	uint DesiredPlayerCount { get; set; }
	uint MaxPlayerCapacity { get; set; }
	string MinFitThreshold { get; set; }
	uint MinPlayerCount { get; set; }
	MatchmakingPlatform Platform { get; set; }
	List<string> Settings { get; set; }
}
