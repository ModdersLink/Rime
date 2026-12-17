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

/// <summary>StabilizerData, in Havana, Venice, Warsaw.</summary>
public interface IStabilizerData : IDataContainer
{
	bool Advanced { get; set; }
	bool AdvancedYaw { get; set; }
	float PitchStrength { get; set; }
	float RollStrength { get; set; }
	float VerticalVelocityStrength { get; set; }
	float YawStrength { get; set; }
}
