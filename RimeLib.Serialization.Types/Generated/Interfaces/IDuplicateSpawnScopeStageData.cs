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

/// <summary>DuplicateSpawnScopeStageData, in Havana, Warsaw.</summary>
public interface IDuplicateSpawnScopeStageData : ISoundScopeStageData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint ClosestCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Distance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool GroupTypes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Time { get; set; }
}
