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

/// <summary>ScenarioWaypointData, in Havana, Venice, Warsaw.</summary>
public interface IScenarioWaypointData : IAbstractLocoWaypointData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IPlayAnimationData> PlayAnimation { get; set; }
	IAntRef ScenarioAntRef { get; set; }
	IScenarioTaskData ScenarioTask { get; set; }
}
