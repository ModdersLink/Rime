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

/// <summary>TeamFilterEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITeamFilterEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	bool GenerateEventForEveryMatchingTeamMember { get; set; }
	bool InvertFilter { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana.</summary>
	bool SupportSpectators { get; set; }
	TeamId Team { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
