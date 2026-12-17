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

/// <summary>ChildRotationBodyData, in Havana, Venice, Warsaw.</summary>
public interface IChildRotationBodyData : IRotationBodyData
{
	float ForceModifier { get; set; }
	float ResetForceInputThreshold { get; set; }
	float ResetForceModifier { get; set; }
	bool UseLinearInput { get; set; }
	float WorldSpaceLockEfficiency { get; set; }
}
