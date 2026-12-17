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

/// <summary>DuplicateSpawnScopeStrategyData, in Venice.</summary>
public interface IDuplicateSpawnScopeStrategyData : ISoundScopeStrategyData
{
	/// <summary>In Venice.</summary>
	uint ClosestCount { get; set; }
	/// <summary>In Venice.</summary>
	float Distance { get; set; }
	/// <summary>In Venice.</summary>
	bool GroupTypes { get; set; }
	/// <summary>In Venice.</summary>
	float Time { get; set; }
}
