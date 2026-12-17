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

/// <summary>MaxInstancesScopeStageData, in Havana, Warsaw.</summary>
public interface IMaxInstancesScopeStageData : ISoundScopeStageData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint Count { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool KeepOldest { get; set; }
}
