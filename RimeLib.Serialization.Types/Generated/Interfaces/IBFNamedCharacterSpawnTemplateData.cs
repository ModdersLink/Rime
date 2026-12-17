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

/// <summary>BFNamedCharacterSpawnTemplateData, in Havana, Warsaw.</summary>
public interface IBFNamedCharacterSpawnTemplateData : ICharacterSpawnTemplateData
{
	/// <summary>In Havana, Warsaw.</summary>
	string DisplayName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsSquadLeader { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OnHumanSquad { get; set; }
}
