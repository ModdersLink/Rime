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

/// <summary>DeathAreaTriggerEntityData, in Venice, Warsaw.</summary>
public interface IDeathAreaTriggerEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Damage { get; set; }
	/// <summary>In Warsaw.</summary>
	float Delay { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Warsaw.</summary>
	bool RunOnce { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeToReturn { get; set; }
}
