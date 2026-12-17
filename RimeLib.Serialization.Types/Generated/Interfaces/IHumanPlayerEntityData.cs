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

/// <summary>HumanPlayerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IHumanPlayerEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableOnDiedInWaterEvent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableOnDiedOnMeleeEvent { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	string LastManStandingSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxReviveCount { get; set; }
	float PlayerKilledDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PostReviveShortRespawnTime { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
