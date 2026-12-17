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

/// <summary>EntitySettings, in Venice, Warsaw.</summary>
public interface IEntitySettings : ISystemSettings
{
	/// <summary>In Venice, Warsaw.</summary>
	bool EditorGameViewEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ExecutionModeType ExecutionMode { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint OutOfEntityBusNetworkIdThreshold { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SpawnSubLevelsFromLogic { get; set; }
}
