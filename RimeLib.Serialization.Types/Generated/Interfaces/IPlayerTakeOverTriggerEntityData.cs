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

/// <summary>PlayerTakeOverTriggerEntityData, in Venice, Warsaw.</summary>
public interface IPlayerTakeOverTriggerEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TeamId TeamId { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeToLoseControl { get; set; }
}
