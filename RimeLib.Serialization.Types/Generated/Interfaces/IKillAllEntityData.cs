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

/// <summary>KillAllEntityData, in Havana, Venice, Warsaw.</summary>
public interface IKillAllEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana.</summary>
	bool FireOnlyIfHackDetected { get; set; }
	/// <summary>In Venice.</summary>
	bool KillAllHumanSoldiers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	KillAllPlayerEnum KillPlayers { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TeamId Team { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
