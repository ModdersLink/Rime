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

/// <summary>OnGroundStateData, in Havana, Venice, Warsaw.</summary>
public interface IOnGroundStateData : ICharacterStateData
{
	float AllowedDistanceFromGround { get; set; }
	bool GroundHugging { get; set; }
	float JumpDelay { get; set; }
	float JumpStaminaPenalty { get; set; }
	bool LimitDownwardVelocity { get; set; }
}
