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

/// <summary>PointSystemParamsAsset, in Havana, Venice, Warsaw.</summary>
public interface IPointSystemParamsAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	float AdrenalineKillHealthLimit { get; set; }
	/// <summary>In Havana.</summary>
	uint CameraSpotAssistX { get; set; }
	float DnfTimeout { get; set; }
	/// <summary>In Venice.</summary>
	float FreefallHeight { get; set; }
	/// <summary>In Warsaw.</summary>
	uint KillStreakHVT { get; set; }
	uint KillStreakX { get; set; }
	float MultiKillTimeLimit { get; set; }
	uint NemesisKillX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimedKillStreakMaxTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimedKillStreakMinTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnanimousSupportThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnanimousSupportTickTime { get; set; }
}
