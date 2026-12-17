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

/// <summary>CharacterStatePoseInfo, in Havana, Venice, Warsaw.</summary>
public interface ICharacterStatePoseInfo : IDataContainer
{
	float AccelerationGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AccelerationGain_TickRateMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AccelerationGain_TickRatePower { get; set; }
	float DecelerationGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DecelerationGain_TickRateMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DecelerationGain_TickRatePower { get; set; }
	CharacterPoseType PoseType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShallowWaterMultiplier { get; set; }
	ISpeedModifierData SpeedModifier { get; set; }
	float SprintGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SprintGain_TickRateMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SprintGain_TickRatePower { get; set; }
	float SprintMultiplier { get; set; }
	float Velocity { get; set; }
}
