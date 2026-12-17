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

/// <summary>TacticalObjectiveEntityData, in Venice, Warsaw.</summary>
public interface ITacticalObjectiveEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	string BriefingSidTeam1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string BriefingSidTeam2 { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string MissionSid { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Team1Timer { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Team2Timer { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
