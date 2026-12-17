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

/// <summary>CharacterInVehicleScenarioEntityData, in Venice, Warsaw.</summary>
public interface ICharacterInVehicleScenarioEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	int ActorId { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Warsaw, Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int LevelId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int PartId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAntRef ScenarioAntRef { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ScenarioId { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
