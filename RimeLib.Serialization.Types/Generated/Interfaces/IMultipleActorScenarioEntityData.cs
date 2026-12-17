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

/// <summary>MultipleActorScenarioEntityData, in Venice, Warsaw.</summary>
public interface IMultipleActorScenarioEntityData : ISpatialEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	int Actor1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor1Part { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Actor1Prepared { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor1SecondPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor2 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor2Part { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Actor2Prepared { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor2SecondPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor3 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor3Part { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Actor3Prepared { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor3SecondPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor4 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor4Part { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Actor4Prepared { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor4SecondPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor5 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor5Part { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Actor5Prepared { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor5SecondPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor6 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor6Part { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Actor6Prepared { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int Actor6SecondPart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool AligningEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CheckActor1Finished { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CheckActor2Finished { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CheckActor3Finished { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CheckActor4Finished { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CheckActor5Finished { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CheckActor6Finished { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ExternalTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int LevelChoice { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ScenarioActive { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ScenarioAntRef { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ScenarioChoice { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseExternalTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseInputEventPlayerAsPlayer1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool WorldSpace { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform WorldSpaceConnectTransform { get; set; }
}
