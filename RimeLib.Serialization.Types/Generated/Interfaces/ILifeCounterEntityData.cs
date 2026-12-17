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

/// <summary>LifeCounterEntityData, in Venice, Warsaw.</summary>
public interface ILifeCounterEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Attacker { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int BaseCount { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DefensiveKillRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Warsaw, Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FallbackTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string FightHarderMessageSid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FightHarderTreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<int> LifeTresholdValues { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ReinforceMessageSid { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<float> ReinforceTable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int ReinforceThreshold { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SetBestSquadSpawner { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SimpleReinforce { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int StartingLifeCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TeamId TeamId { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int UiShowCountLowerThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int UiShowCountUpperThreshold { get; set; }
}
