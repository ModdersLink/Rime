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

/// <summary>MaxInstancesScopeStrategyData, in Venice.</summary>
public interface IMaxInstancesScopeStrategyData : ISoundScopeStrategyData
{
	/// <summary>In Venice.</summary>
	uint Count { get; set; }
	/// <summary>In Venice.</summary>
	bool KeepOldest { get; set; }
}
