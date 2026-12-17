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

/// <summary>KillCounterEntityData, in Havana, Venice, Warsaw.</summary>
public interface IKillCounterEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	float EnemyWeight { get; set; }
	bool IgnoreAI { get; set; }
	IKillWeight NeutralTeamWeight { get; set; }
	/// <summary>In Havana.</summary>
	IKillWeight NoAttackerKillWeight { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	TeamId TeamId { get; set; }
	IKillWeight TeamKillWeight { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
