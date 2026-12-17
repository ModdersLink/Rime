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

/// <summary>CharacterSprintData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterSprintData : IDataContainer
{
	bool AllowContinousSprinting { get; set; }
	float SprintMinimumPower { get; set; }
	float SprintPowerDecreasePerSecond { get; set; }
	float SprintPowerIncreasePerSecond { get; set; }
}
