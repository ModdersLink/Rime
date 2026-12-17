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

/// <summary>ParachuteStateData, in Havana, Venice, Warsaw.</summary>
public interface IParachuteStateData : ICharacterStateData
{
	float AngleOfAttack { get; set; }
	float BankOffset { get; set; }
	float BrakeOffset { get; set; }
	float DeployTime { get; set; }
	float ForwardDragCoefficient { get; set; }
	float MaxPitchVelocity { get; set; }
	float MaxRollVelocity { get; set; }
	float MaxYawVelocity { get; set; }
	float TerminalVelocity { get; set; }
	float ThrottleOffset { get; set; }
}
