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

/// <summary>SoldierSprintSettingsData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierSprintSettingsData : IDataContainer
{
	float Fov { get; set; }
	float FovInDelay { get; set; }
	float FovInTime { get; set; }
	float FovOutDelay { get; set; }
	float FovOutTime { get; set; }
	float RecoverTime { get; set; }
	float SprintToProneRecoverTime { get; set; }
}
