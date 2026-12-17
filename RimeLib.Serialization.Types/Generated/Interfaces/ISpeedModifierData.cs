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

/// <summary>SpeedModifierData, in Havana, Venice, Warsaw.</summary>
public interface ISpeedModifierData : IEbxSerializable
{
	float BackwardConstant { get; set; }
	float ForwardConstant { get; set; }
	float LeftConstant { get; set; }
	float RightConstant { get; set; }
}
