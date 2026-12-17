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

/// <summary>HavanaRadarSweepComponentData, in Havana.</summary>
public interface IHavanaRadarSweepComponentData : IRadarSweepComponentData, IGameComponentData
{
	/// <summary>In Havana.</summary>
	float AngleToCheck { get; set; }
}
