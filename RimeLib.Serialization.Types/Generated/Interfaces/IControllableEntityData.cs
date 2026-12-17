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

/// <summary>ControllableEntityData, in Havana, Venice, Warsaw.</summary>
public interface IControllableEntityData : IGamePhysicsEntityData
{
	TeamId DefaultTeam { get; set; }
	bool FakeImmortal { get; set; }
	bool ForceForegroundRendering { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnorePhysicsCorrection { get; set; }
	bool Immortal { get; set; }
	float LowHealthThreshold { get; set; }
	bool ResetTeamOnLastPlayerExits { get; set; }
	bool UsePrediction { get; set; }
}
