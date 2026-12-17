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

/// <summary>SoldierParachuteComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierParachuteComponentData : IComponentData
{
	IAimingConstraintsData AimingConstraints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoDeployEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoDeployGroundDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoDeployInitialDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AutoDeployMinGroundDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoDeployOnceOnSpawnOnly { get; set; }
	ISoldierParachuteBinding Binding { get; set; }
	/// <summary>In Havana.</summary>
	float DeployTime { get; set; }
	float UndeployTime { get; set; }
}
