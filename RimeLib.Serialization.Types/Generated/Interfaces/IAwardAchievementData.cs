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

/// <summary>AwardAchievementData, in Havana, Venice, Warsaw.</summary>
public interface IAwardAchievementData : IAwardData
{
	/// <summary>In Havana, Warsaw.</summary>
	IDurangoAchievementSettings DurangoSpecific { get; set; }
}
